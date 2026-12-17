using Restaurant.System.Data;
using Restaurant.System.Data.Interfaces;
using Restaurant.System.Models.Entities;

namespace Restaurant.System.Data.Repositories
{
    public class OpaqueCredentialService : IOpaqueCredentialService
    {
        private readonly IRepository<OpaqueCredential> _repository;

        public OpaqueCredentialService(
            IRepository<OpaqueCredential> repository)
        {
            _repository = repository;
        }

        public async Task<OpaqueCredential?> GetByUserIdAsync(Guid userId)
        {
            return (await _repository.GetByFieldAsync(
                x => x.UserId == userId)).FirstOrDefault();
        }

        public async Task<OpaqueCredential?> GetByCredentialIdAsync(Guid credentialId)
        {
            return (await _repository.GetByFieldAsync(
                x => x.CredentialId == credentialId)).FirstOrDefault();
        }

        public async Task AddAsync(OpaqueCredential credential)
        {
            await _repository.AddAsync(credential);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(OpaqueCredential credential)
        {
            await _repository.UpdateAsync(credential);
            await _repository.SaveChangesAsync();
        }
    }
}