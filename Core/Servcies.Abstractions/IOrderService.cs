using Shared.Order;

namespace Servcies.Abstractions
{
    public interface IOrderService
    {
        //Get Order By Id  =>
        Task<OrderResult> GetOrderByIdAsync(Guid id);




        //Create Order =>
        public Task<OrderResult> CreateOrUpdateOrderAsync(OrderRequest request, string userEmail);
    }
}
