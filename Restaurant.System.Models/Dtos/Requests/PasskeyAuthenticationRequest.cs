namespace Restaurant.System.Models.Dtos.Requests
{
    public class PasskeyAuthenticationRequest
    {
        public required string ChallengeId { get; set; }
        public required string Credential { get; set; }
    }
}