namespace Restaurant.System.Models.Entities
{
    public class PasskeyCredential
    {
        public int Id { get; set; }
        public Guid PasskeyId { get; set; }
        public Guid UserId { get; set; }
        public byte[] CredentialId { get; set; }
        public byte[] PublicKey { get; set; }
        public uint SignCount { get; set; }
        public string DisplayName { get; set; } = String.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? LastUsedDate { get; set; }
        public User UserInfo { get; set; } = null!; // Foreign Key
        public Guid? AaGuid { get; set; }
    }
}