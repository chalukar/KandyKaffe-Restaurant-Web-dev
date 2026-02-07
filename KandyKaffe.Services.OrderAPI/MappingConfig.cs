using AutoMapper;
using KandyKaffe.Services.OrderAPI.Models.Dto;
using KandyKaffe.Services.OrderAPI.Models;


namespace KandyKaffe.Services.OrderAPI
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<OrderHeaderDto, CartHeaderDto>()
                    .ForMember(dest => dest.CartTotal, u => u.MapFrom(src => src.OrderTotal))
                    .ReverseMap()
                    .ForMember(dest => dest.OrderTotal, u => u.MapFrom(src => src.CartTotal));

                config.CreateMap<CartDetailsDto, OrderDetailsDto>()
                .ForMember(dest => dest.ProductName, u => u.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price, u => u.MapFrom(src => src.Product.Price));

                config.CreateMap<OrderDetailsDto, CartDetailsDto>();

                config.CreateMap<OrderHeader, OrderHeaderDto>().ReverseMap();
                config.CreateMap<OrderDetailsDto, OrderDetails>().ReverseMap();

                config.CreateMap<OrderStatusHistory, OrderStatusHistoryDto>().ReverseMap();
            });
            return mappingConfig;
        }

    }
}
