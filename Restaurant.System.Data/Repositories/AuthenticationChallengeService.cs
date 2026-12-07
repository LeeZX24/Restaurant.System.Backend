using Restaurant.System.Data.Interfaces;
using Restaurant.System.Models.Entities;
using Restaurant.System.Models.Enums;

namespace Restaurant.System.Data.Repositories
{
    public class AuthenticationChallengeService : IAuthenticationChallengeService
    {
        private readonly IRepository<AuthenticationChallenge> _authenticationChallengeRepository;

        public AuthenticationChallengeService(IRepository<AuthenticationChallenge> AuthenticationChallengeRepository)
        {
            _authenticationChallengeRepository = AuthenticationChallengeRepository;
        }

        public async Task<AuthenticationChallenge?> GetByChallengeIdAsync(
            Guid challengeId,
            CancellationToken cancellationToken = default)
        {
            return (await _authenticationChallengeRepository.GetByFieldAsync(
                x => x.ChallengeId == challengeId)).FirstOrDefault();
        }

        public async Task AddAsync(
            AuthenticationChallenge challenge,
            CancellationToken cancellationToken = default)
        {
            await _authenticationChallengeRepository.AddAsync(challenge);
            await _authenticationChallengeRepository.SaveChangesAsync();
        }

         public async Task<bool> ConsumeAsync(
            Guid challengeId,
            AuthenticationChallengeType challengeType,
            Guid? userId,
            DateTime consumedAt,
            CancellationToken cancellationToken = default)
        {
            var challenge = await GetByChallengeIdAsync(challengeId);

            if (challenge is null ||
                challenge.ChallengeType != challengeType ||
                challenge.UserId != userId ||
                challenge.ConsumedAt is not null ||
                challenge.ExpiresAt <= consumedAt)
            {
                return false;
            }

            challenge.ConsumedAt = consumedAt;
            await _authenticationChallengeRepository.UpdateByFieldAsync(
                x => x.ChallengeId == challengeId && x.UserId == userId,
                x => x.ConsumedAt,
                x => consumedAt);

            await _authenticationChallengeRepository.SaveChangesAsync();

             return true;
        }

        public async Task DeleteExpiredAsync(
            DateTime currentDate,
            CancellationToken cancellationToken = default)
        {
            await _authenticationChallengeRepository.DeleteByFieldAsync(
                x => x.ExpiresAt <= currentDate);
        }
    }
}