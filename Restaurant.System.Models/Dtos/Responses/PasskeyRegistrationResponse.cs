using Restaurant.System.Models.Dtos.Shared.Base;

namespace Restaurant.System.Models.Dtos.Responses
{
    public class PasskeyRegistrationResponse: BaseResponseDto
    {
        public required string ChallengeId { get; set; }
        public required string Options { get; set; }
    }
}