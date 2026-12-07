namespace Restaurant.System.Models.Dtos.Responses
{
    public class PasskeyAuthenticationResponse
    {
        public required string ChallengeId { get; set; }
        public required string Options { get; set; }
    }
}