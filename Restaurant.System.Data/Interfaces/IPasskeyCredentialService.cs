using Restaurant.System.Models.Entities;

namespace Restaurant.System.Data.Interfaces
{
    public interface IPasskeyCredentialService
    {
        Task<PasskeyCredential?> GetByCredentialIdAsync(
        byte[] credentialId,
        CancellationToken cancellationToken = default);

        Task<List<PasskeyCredential>> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            PasskeyCredential credential,
            CancellationToken cancellationToken = default);

        Task UpdateAsync(
            PasskeyCredential credential,
            CancellationToken cancellationToken = default);
    }
    
}