using System.Text.Json;
using Fido2NetLib;
using Fido2NetLib.Objects;
using Restaurant.System.Data.Interfaces;
using Restaurant.System.Data.Repositories;
using Restaurant.System.Models.Dtos.Requests;
using Restaurant.System.Models.Dtos.Responses;
using Restaurant.System.Models.Entities;
using Restaurant.System.Models.Enums;
using Restaurant.System.Services.Interfaces.Auth;

namespace Restaurant.System.Services.Services.Auth
{
    public class PasskeyService : IPasskeyService
    {
        private readonly IFido2 _fido2;
        private readonly IUserService _userService;
        private readonly IStaffService _staffService;
        private readonly IMemberService _memberService;
        private readonly IPasskeyCredentialService _credentialService;
        private readonly IAuthenticationChallengeService _challengeService;

        private readonly IAuthService _authService;

        public PasskeyService(
            IFido2 fido2,
            IUserService userService,
            IStaffService staffService,
            IMemberService memberService,
            IPasskeyCredentialService credentialService,
            IAuthenticationChallengeService challengeService,
            IAuthService authService)
        {
            _fido2 = fido2;
            _userService = userService;
            _staffService = staffService;
            _memberService = memberService;
            _credentialService = credentialService;
            _challengeService = challengeService;
            _authService = authService;
        }

        public async Task<PasskeyRegistrationResponse> StartRegistrationAsync(
            Guid userId,
            UserType userType)
        {
            var user = (await _userService.GetUserSessionByType(userId, userType)) ?? throw new InvalidOperationException("User not found.");

            string name;
            string displayName;

            if (userType.ToString() == "Staff" || userType.ToString() == "Administrator")
            {
                var staff = (await _staffService.GetStaffByUserId(userId)) ?? throw new InvalidOperationException("Staff not found.");

                name = staff.Username;
                displayName = $"{staff.FirstName} {staff.LastName}".Trim();
            }
            else if (userType.ToString() == "Member")
            {
                var member = (await _memberService.GetMemberByCustomer(userId)) ?? throw new InvalidOperationException("Member not found.");

                name = member.Email;
                displayName = member.FullName;
            }
            else
            {
                throw new InvalidOperationException(
                    "Unsupported account type.");
            }

            var existingCredentials =
                await _credentialService.GetByUserIdAsync(userId);

            var excludeCredentials = existingCredentials
                .Select(x => new PublicKeyCredentialDescriptor(
                    x.CredentialId))
                .ToList();

            var fidoUser = new Fido2User
            {
                Id = userId.ToByteArray(),
                Name = name,
                DisplayName = displayName
            };

            var options = _fido2.RequestNewCredential(
                new RequestNewCredentialParams
                {
                    User = fidoUser,
                    ExcludeCredentials = excludeCredentials,
                    AuthenticatorSelection = new AuthenticatorSelection
                    {
                        ResidentKey = ResidentKeyRequirement.Required,
                        UserVerification = UserVerificationRequirement.Preferred
                    },
                    AttestationPreference =
                        AttestationConveyancePreference.None
                });

            var now = DateTime.UtcNow;

            var challenge = new AuthenticationChallenge
            {
                ChallengeId = Guid.CreateVersion7(),
                Challenge = options.Challenge,
                OptionsJson = options.ToJson(),
                ChallengeType =
                    AuthenticationChallengeType.PasskeyRegistration,
                UserId = userId,
                CreatedDate = now,
                ExpiresAt = now.AddMinutes(5)
            };

            await _challengeService.AddAsync(challenge);

            return new PasskeyRegistrationResponse
            {
                ChallengeId = challenge.ChallengeId.ToString(),
                Options = options.ToJson()
            };
        }

        public async Task CompleteRegistrationAsync(
            Guid userId,
            PasskeyRegistrationRequest request)
        {
            // 1. Validate challenge ID
            if (!Guid.TryParse(request.ChallengeId, out var challengeId))
            {
                throw new InvalidOperationException("Invalid challenge ID.");
            }

            // 2. Retrieve the stored challenge
            var challenge = await _challengeService.GetByChallengeIdAsync(
                challengeId);

            if (challenge is null)
            {
                throw new InvalidOperationException(
                    "Registration challenge not found.");
            }

            if (challenge.UserId != userId ||
                challenge.ChallengeType !=
                    AuthenticationChallengeType.PasskeyRegistration ||
                challenge.ConsumedAt is not null ||
                challenge.ExpiresAt <= DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "Registration challenge is invalid or expired.");
            }

            // 3. Deserialize the original registration options
            var originalOptions =
                CredentialCreateOptions.FromJson(challenge.OptionsJson);

            // 4. Deserialize the browser's attestation response
            var attestationResponse =
                JsonSerializer.Deserialize<AuthenticatorAttestationRawResponse>(
                    request.Credential,
                    new JsonSerializerOptions(JsonSerializerDefaults.Web))
                ?? throw new InvalidOperationException(
                    "Invalid passkey registration response.");

            // 5. Consume the challenge before verification
            var consumed = await _challengeService.ConsumeAsync(
                challengeId,
                AuthenticationChallengeType.PasskeyRegistration,
                userId,
                DateTime.UtcNow);

            if (!consumed)
            {
                throw new InvalidOperationException(
                    "Registration challenge has already been used.");
            }

            // 6. Verify credential ID uniqueness
            IsCredentialIdUniqueToUserAsyncDelegate uniqueCallback =
                async (args, cancellationToken) =>
                {
                    var existing =
                        await _credentialService.GetByCredentialIdAsync(
                            args.CredentialId,
                            cancellationToken);

                    return existing is null;
                };

            // 7. Verify the attestation response
            var result = await _fido2.MakeNewCredentialAsync(
                new MakeNewCredentialParams
                {
                    AttestationResponse = attestationResponse,
                    OriginalOptions = originalOptions,
                    IsCredentialIdUniqueToUserCallback = uniqueCallback
                });

            // 8. Save the verified credential
            var credential = new PasskeyCredential
            {
                PasskeyId = Guid.CreateVersion7(),
                UserId = userId,
                CredentialId = result.Id,
                PublicKey = result.PublicKey,
                SignCount = result.SignCount,
                DisplayName = string.IsNullOrWhiteSpace(request.DisplayName)
                    ? "My Passkey"
                    : request.DisplayName.Trim(),
                CreatedDate = DateTime.UtcNow,
                LastUsedDate = null
            };

            await _credentialService.AddAsync(credential);
        }

        public async Task<PasskeyAuthenticationResponse> StartAuthenticationAsync()
        {
            // 1. Generate authentication options.
            // Empty AllowedCredentials enables discoverable credential login.
            var options = _fido2.GetAssertionOptions(
                new GetAssertionOptionsParams
                {
                    AllowedCredentials =
                        new List<PublicKeyCredentialDescriptor>(),

                    UserVerification =
                        UserVerificationRequirement.Preferred
                });

            // 2. Store the challenge.
            var now = DateTime.UtcNow;

            var challenge = new AuthenticationChallenge
            {
                ChallengeId = Guid.CreateVersion7(),
                Challenge = options.Challenge,
                OptionsJson = options.ToJson(),
                ChallengeType =
                    AuthenticationChallengeType.PasskeyAuthentication,
                UserId = null,
                CreatedDate = now,
                ExpiresAt = now.AddMinutes(5)
            };

            await _challengeService.AddAsync(challenge);

            // 3. Return options to Angular.
            return new PasskeyAuthenticationResponse
            {
                ChallengeId = challenge.ChallengeId.ToString(),
                Options = options.ToJson()
            };
        }

        public async Task<AppLoginResponse> CompleteAuthenticationAsync(PasskeyAuthenticationRequest request)
        {
            // 1. Validate challenge ID
            if (!Guid.TryParse(request.ChallengeId, out var challengeId))
            {
                throw new InvalidOperationException("Invalid challenge ID.");
            }

            // 2. Retrieve stored challenge
            var challenge = await _challengeService.GetByChallengeIdAsync(
                challengeId);

            if (challenge is null)
            {
                throw new InvalidOperationException(
                    "Authentication challenge not found.");
            }

            if (challenge.UserId is not null ||
                challenge.ChallengeType !=
                    AuthenticationChallengeType.PasskeyAuthentication ||
                challenge.ConsumedAt is not null ||
                challenge.ExpiresAt <= DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "Authentication challenge is invalid or expired.");
            }

            // 3. Deserialize original assertion options
            var originalOptions =
                AssertionOptions.FromJson(challenge.OptionsJson);

            // 4. Deserialize browser assertion
            var assertionResponse =
                JsonSerializer.Deserialize<AuthenticatorAssertionRawResponse>(
                    request.Credential,
                    new JsonSerializerOptions(JsonSerializerDefaults.Web))
                ?? throw new InvalidOperationException(
                    "Invalid passkey authentication response.");

            // 5. Find registered credential by its raw credential ID
            var credential =
                await _credentialService.GetByCredentialIdAsync(
                    assertionResponse.RawId);

            if (credential is null)
            {
                throw new UnauthorizedAccessException(
                    "Passkey not recognized.");
            }

            // 6. Consume challenge before verification
            var consumed = await _challengeService.ConsumeAsync(
                challengeId,
                AuthenticationChallengeType.PasskeyAuthentication,
                null,
                DateTime.UtcNow);

            if (!consumed)
            {
                throw new InvalidOperationException(
                    "Authentication challenge has already been used.");
            }

            // 7. Verify user handle ownership
            IsUserHandleOwnerOfCredentialIdAsync userHandleCallback =
                 (args, cancellationToken) =>
                {
                    var expectedUserHandle = credential.UserId.ToByteArray();

                    var isValid =
                        args.UserHandle is not null &&
                        args.UserHandle.SequenceEqual(expectedUserHandle) &&
                        args.CredentialId.SequenceEqual(credential.CredentialId);

                    return Task.FromResult(isValid);
                };

            // 8. Verify assertion
            var result = await _fido2.MakeAssertionAsync(
                new MakeAssertionParams
                {
                    AssertionResponse = assertionResponse,
                    OriginalOptions = originalOptions,
                    StoredPublicKey = credential.PublicKey,
                    StoredSignatureCounter = credential.SignCount,
                    IsUserHandleOwnerOfCredentialIdCallback =
                        userHandleCallback
                });

            // 9. Update credential usage information
            credential.SignCount = result.SignCount;
            credential.LastUsedDate = DateTime.UtcNow;

            await _credentialService.UpdateAsync(credential);

            // 10. Retrieve associated user session
            var user = await _userService.GetUserSession(
                credential.UserId);

            if (user is null)
            {
                throw new UnauthorizedAccessException(
                    "User account not found.");
            }

            // 11. Complete account login and issue JWT
            return await _authService.PasskeyLoginAsync(
                credential.UserId,
                user.UserType);
        }
    }
}