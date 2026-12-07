using Restaurant.System.Models.Dtos.Shared.Base;

namespace Restaurant.System.Models.Dtos.Requests
{
    public class PasskeyRegistrationRequest: BaseRequestDto
    {
        public required string ChallengeId { get; set; }
        public required string Credential { get; set; }
        public string? DisplayName { get; set; }
    }
}