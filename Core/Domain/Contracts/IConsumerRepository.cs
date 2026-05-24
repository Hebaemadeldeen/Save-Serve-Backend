using Domain.Entities;

namespace Domain.Contracts
{
    public interface IConsumerRepository : IGenericRepository<Consumer, int>
    {
        Task<Consumer?> GetByUserIdAsync(string userId);
        Task<IEnumerable<Consumer>> GetByGenderAsync(string gender);
        Task<IEnumerable<Consumer>> GetByAgeRangeAsync(int minAge, int maxAge);
    }
}
