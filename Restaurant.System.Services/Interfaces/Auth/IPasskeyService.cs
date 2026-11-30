using Restaurant.System.Models.Dtos.Requests;
using Restaurant.System.Models.Dtos.Responses;
using Restaurant.System.Models.Enums;

namespace Restaurant.System.Services.Interfaces.Auth
{
    public interface IPasskeyService
    {
         Task<PasskeyRegistrationResponse> StartRegistrationAsync(Guid userId, UserType userType);
         Task CompleteRegistrationAsync(Guid userId, PasskeyRegistrationRequest request);
         Task<PasskeyAuthenticationResponse> StartAuthenticationAsync();
         Task<AppLoginResponse> CompleteAuthenticationAsync(PasskeyAuthenticationRequest request);
    }
}

