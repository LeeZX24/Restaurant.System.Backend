namespace Restaurant.System.Models.Entities
{
    public class AuthenticationSession
    {
        public int Id { get; set; }
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; }
        public byte[] RefreshTokenHash { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public User UserInfo { get; set; } = null!; // Foreign Key
    }
}