using AutoMapper;
using eAviaSales.Domain.Entities;
using eAviaSales.Domain.Models;

namespace eAviaSales.BusinessLayer.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User
            CreateMap<UserData, UserDto>();
            CreateMap<UserRegisterDto, UserData>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.RegisteredOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(_ => "User"))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));

            // Product / Ticket
            CreateMap<ProductData, ProductDto>()
                .ForMember(dest => dest.InStock, opt => opt.MapFrom(src => src.IsAvailable()));
            CreateMap<ProductDto, ProductData>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // Order
            CreateMap<OrderData, OrderDto>();
            CreateMap<OrderDto, OrderData>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TotalPrice, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Pending"));
        }
    }
}
