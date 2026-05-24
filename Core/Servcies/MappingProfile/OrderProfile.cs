using AutoMapper;
using Domain.Entities.OrderEntities;
using Shared.Order;

namespace Servcies.MappingProfile
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderRequest, Order>();
            CreateMap<Order, OrderResult>();
            CreateMap<shippingDetails, ShippingDetailsDto>();
            CreateMap<ShippingDetailsDto, shippingDetails>();
            CreateMap<OrderItem, OrderitemDto>();
            CreateMap<OrderitemDto, OrderItem>();

        }
    }
}
