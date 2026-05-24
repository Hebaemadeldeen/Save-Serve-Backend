using Shared.Consumer;

namespace Servcies.Abstractions
{
    public interface IConsumerService
    {
        Task<ConsumerDto> GetByIdAsync(int id);
        Task<IEnumerable<ConsumerDto>> GetAllAsync();
        Task<ConsumerDto> GetByUserIdAsync(string userId);
        Task<ConsumerDto> CreateAsync(CreateConsumerDto dto, string userId);
        Task<ConsumerDto> UpdateAsync(int id, UpdateConsumerDto dto);
        Task DeleteAsync(int id);
    }
}
