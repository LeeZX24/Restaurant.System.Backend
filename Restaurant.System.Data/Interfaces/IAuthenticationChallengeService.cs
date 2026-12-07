
using Restaurant.System.Models.Entities;
using Restaurant.System.Models.Enums;

namespace Restaurant.System.Data.Interfaces
{
    public interface IAuthenticationChallengeService
    {
        Task<AuthenticationChallenge?> GetByChallengeIdAsync(
            Guid challengeId,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            AuthenticationChallenge challenge,
            CancellationToken cancellationToken = default);
        Task<bool> ConsumeAsync(
            Guid challengeId,
            AuthenticationChallengeType challengeType,
            Guid? userId,
            DateTime consumedAt,
            CancellationToken cancellationToken = default);

        Task DeleteExpiredAsync(
            DateTime currentDate,
            CancellationToken cancellationToken = default);
        }
    
}