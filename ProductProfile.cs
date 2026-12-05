using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductEntity, ProductEntityDto>();
            CreateMap<ProductEntityDto, ProductEntity>();

            CreateMap<ProductImageEntity, ProductImageEntityDto>();
            CreateMap<ProductImageEntityDto, ProductImageEntity>();
        }
    }
}
