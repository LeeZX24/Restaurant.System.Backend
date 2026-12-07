using Restaurant.System.Data;
using Restaurant.System.Data.Interfaces;
using Restaurant.System.Models.Entities;

namespace Restaurant.System.Data.Repositories
{
    public class PasskeyCredentialService : IPasskeyCredentialService
    {
        private readonly IRepository<PasskeyCredential> _repository;

        public PasskeyCredentialService(
            IRepository<PasskeyCredential> repository)
        {
            _repository = repository;
        }

        public async Task<PasskeyCredential?> GetByCredentialIdAsync(
            byte[] credentialId,
            CancellationToken cancellationToken = default)
        {
            return (await _repository.GetByFieldAsync(
                x => x.CredentialId == credentialId)).FirstOrDefault();
        }

        public async Task<List<PasskeyCredential>> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _repository.GetByFieldAsync(
                x => x.UserId == userId);
        }

        public async Task AddAsync(
            PasskeyCredential credential,
            CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(credential);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(
            PasskeyCredential credential,
            CancellationToken cancellationToken = default)
        {
            await _repository.UpdateAsync(credential);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();
        }
    }
}