using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.System.Controllers.Controllers.Base;
using Restaurant.System.Models.Dtos.Requests;
using Restaurant.System.Models.Dtos.Responses;
using Restaurant.System.Models.Enums;
using Restaurant.System.Services.Interfaces.Auth;

namespace Restaurant.System.Controllers.Controllers.Auth
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IPasskeyService _passkeyService;

        public AuthController(
            IAuthService authService,
            IPasskeyService passkeyService
        )
        {
            _authService = authService;
            _passkeyService = passkeyService;
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Auth API v1");
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<AppLoginResponse>> Login([FromBody] AppLoginRequest loginDetails)
        {
            try
            {
                Console.WriteLine("Details -> ", loginDetails);
                if(loginDetails == null || string.IsNullOrEmpty(loginDetails.Identifier) || string.IsNullOrEmpty(loginDetails.Password))
                    return BadRequest(new { Message = "Invalid login request" });

                var response = await _authService.LoginAsync(loginDetails);
                
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : ", ex.Message);
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }

        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<AppRegisterResponse>> Register([FromBody] AppRegisterRequest registerDetails)
        {
            try
            {
                var res = await _authService.RegisterAsync(registerDetails);

                if (res.IsFailed) return BadRequest(new { Message = res.Message });

                return Ok(res);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }

        }

        [HttpPost("logout")]
        public async Task<ActionResult<AppLogoutResponse>> Logout([FromBody] AppLogoutRequest logoutDetails)
        {
            try
            {
                var res = await _authService.LogoutAsync(logoutDetails);

                if (res.IsFailed) return BadRequest(new { Message = res.Message });

                return Ok(res);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }
        }

        [HttpPut("change-password")]
        public async Task<ActionResult<AppChangePasswordResponse>> ChangePassword([FromBody] AppChangePasswordRequest changePasswordDetails)
        {
            try
            {
                var res = await _authService.ChangePasswordAsync(changePasswordDetails);

                if (res.IsFailed) return BadRequest(new { Message = res.Message });

                return Ok(res);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }
        }

        [Authorize]
        [HttpPost("passkeys/register/start")]
        public async Task<IActionResult> StartPasskeyRegistration()
        {
            Console.WriteLine("START REGISTRATION ACTION REACHED");
            try
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User ID claim is missing.");
                var userTypeClaim = User.FindFirstValue("UserType") ?? throw new UnauthorizedAccessException("User Type claim is missing.");

                if(!Guid.TryParse(userIdClaim, out var userId)) throw new UnauthorizedAccessException("Invalid User ID claim.");

                if (!Enum.TryParse<UserType>(userTypeClaim, true, out var userType)) 
                    throw new UnauthorizedAccessException($"Invalid User Type claim: {userTypeClaim}");

                var response = await _passkeyService.StartRegistrationAsync(
                    userId,
                    userType);

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Authorization Error: {ex}");

                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Passkey Registration Error: {ex}");
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }
        }

        [Authorize]
        [HttpPost("passkeys/register/finish")]
        public async Task<IActionResult> CompletePasskeyRegistration([FromBody] PasskeyRegistrationRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if(!Guid.TryParse(userIdClaim, out var userId)) throw new UnauthorizedAccessException("Invalid User ID claim.");

                await _passkeyService.CompleteRegistrationAsync(userId, request);

                return Ok(new { Message = "Passkey registered successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Authorization Error: {ex}");

                return Unauthorized(new { Message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Internal server error" }); // 500
            }
        }

        [AllowAnonymous]
        [HttpPost("passkeys/login/start")]
        public async Task<IActionResult> StartPasskeyLogin()
        {
            try
            {
                var response =
                    await _passkeyService.StartAuthenticationAsync();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Passkey Login Start Error: {ex}");

                return StatusCode(500, new
                {
                    Message = "Failed to start passkey authentication."
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("passkeys/login/finish")]
        public async Task<IActionResult> CompletePasskeyLogin([FromBody] PasskeyAuthenticationRequest request)
        {
            try
            {
                var response =
                    await _passkeyService.CompleteAuthenticationAsync(request);

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Passkey Login Error: {ex}");

                return StatusCode(500, new
                {
                    Message = "Failed to authenticate using passkey."
                });
            }
        }
    }
}


