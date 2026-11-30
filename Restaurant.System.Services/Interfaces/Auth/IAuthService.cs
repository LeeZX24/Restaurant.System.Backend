using Restaurant.System.Models.Dtos.Requests;
using Restaurant.System.Models.Dtos.Responses;
using Restaurant.System.Models.Enums;

namespace Restaurant.System.Services.Interfaces.Auth
{
    public interface IAuthService
    {
        public Task<AppLoginResponse> LoginAsync(AppLoginRequest loginDetails);

        public Task<AppRegisterResponse> RegisterAsync(AppRegisterRequest registerDetails);

        public Task<AppLogoutResponse> LogoutAsync(AppLogoutRequest logoutDetails);

        public Task<AppChangePasswordResponse> ChangePasswordAsync(AppChangePasswordRequest changePasswordDetails);

        Task<AppLoginResponse> PasskeyLoginAsync(Guid userId, UserType userType);
    }
}