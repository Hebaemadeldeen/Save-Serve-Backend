using Shared;
using Shared.Fooditem;

namespace Domain.Contracts
{
    public interface IFoodItemRepository
    {
        Task<PagedResult<FoodItemDto>> GetAllAsync(
            FoodItemFilterDto filter,
            PaginationDto pagination);

        Task<FoodItemDetailsDto> GetByIdAsync(int id);
    }
}
