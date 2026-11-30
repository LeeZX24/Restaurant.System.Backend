using Restaurant.System.Models.Enums;

namespace Restaurant.System.Models.Entities
{
    public class AuthenticationChallenge
    {
        public int Id { get; set; }
        public Guid ChallengeId { get; set; } = Guid.CreateVersion7();
        public required byte[] Challenge { get; set; }
        public required string OptionsJson { get; set; }
        public AuthenticationChallengeType ChallengeType { get; set; }
        public Guid? UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? ConsumedAt { get; set; }
    }
}
