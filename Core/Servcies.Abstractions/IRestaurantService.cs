using Shared;
using Shared.Restaurant;

namespace Servcies.Abstractions
{
    public interface IRestaurantService
    {
        Task<RestaurantDto> GetByIdAsync(int id);
        Task<IEnumerable<RestaurantDto>> GetAllAsync();
        Task<RestaurantDto> GetByUserIdAsync(string userId);
        Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto, string userId);
        Task<RestaurantDto> UpdateAsync(int id, UpdateRestaurantDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<RestaurantDto>> GetByTypeAsync(string type);
    }
}
