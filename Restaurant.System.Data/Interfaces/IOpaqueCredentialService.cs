using Restaurant.System.Models.Entities;

namespace Restaurant.System.Data.Interfaces
{
    public interface IOpaqueCredentialService
    {
        Task<OpaqueCredential?> GetByUserIdAsync(Guid userId);
        Task<OpaqueCredential?> GetByCredentialIdAsync(Guid credentialId);
        Task AddAsync(OpaqueCredential credential);
        Task UpdateAsync(OpaqueCredential credential);
    }
}

