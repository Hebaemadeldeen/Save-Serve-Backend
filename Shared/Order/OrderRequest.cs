namespace Shared.Order
{
    public class OrderRequest
    {
        public string BasketId { get; init; }
        public ShippingDetailsDto shipToAddress { get; init; }
    }
}
