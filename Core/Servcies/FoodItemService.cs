using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Servcies.Abstractions;
using Shared;
using Shared.Fooditem;

namespace Servcies
{
    public class FoodItemService : IFoodItemService
    {
        private readonly IFoodItemRepository _foodItemRepository;
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public FoodItemService(IFoodItemRepository foodItemRepository, IRestaurantRepository restaurantRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _foodItemRepository = foodItemRepository;
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<FoodItemDto>> GetAllAsync(FoodItemFilterDto filter, PaginationDto pagination)
        {
            // نستخدم الـ Repository مباشرة، هذا هو الأكثر أماناً
            return await _foodItemRepository.GetAllAsync(filter, pagination);
        }

        public async Task<FoodItemDetailsDto> CreateAsync(CreateFoodItemDto dto, string userId, string role)
        {
            // التأكد من جلب المطعم أولاً
            var restaurant = await _restaurantRepository.GetByUserIdAsync(userId);
            if (role != "Admin" && restaurant == null) throw new Exception("Restaurant not found");

            var entity = new FoodItem
            {
                Name = dto.Name,
                Status = dto.Status ?? "Available",
                Price = dto.Price,
                ExpiryDate = dto.ExpiryDate,
                QuantityAvailable = dto.QuantityAvailable,
                CategoryId = dto.CategoryId == 0 ? 1 : dto.CategoryId,
                Description = dto.Description ?? "Fresh surplus item",
                DiscountPercent = dto.DiscountPercent,
                RestaurantId = (role == "Admin" ? dto.RestaurantId : restaurant?.Id) ?? 0
            };

            await _unitOfWork.GetRepository<FoodItem, int>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return await _foodItemRepository.GetByIdAsync(entity.Id);
        }

        // اتركي الـ Update و Delete كما كانوا في مشروعك الأصلي (بما أنكِ قمتِ بـ Undo)
        // إذا كان لديكِ كود أصلي لهما، ضعيه هنا.

        public async Task<FoodItemDetailsDto> GetByIdAsync(int id) => await _foodItemRepository.GetByIdAsync(id);
        public async Task<FoodItemDetailsDto> UpdateAsync(int id, UpdateFoodItemDto dto, string userId, string role) => throw new NotImplementedException();
        public async Task<bool> DeleteAsync(int id, string userId, string role) => throw new NotImplementedException();
    }
}