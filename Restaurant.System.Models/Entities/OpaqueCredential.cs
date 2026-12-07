namespace Restaurant.System.Models.Entities
{
    public class OpaqueCredential
    {
        public int Id { get; set; }
        public Guid CredentialId { get; set; }
        public Guid UserId { get; set; }
        public byte[] CredentialRecord { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public User UserInfo { get; set; } = null!; // Foreign Key
    }
}