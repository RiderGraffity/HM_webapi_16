using HM_webapi_7.Model;
using AutoMapper;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserEntity, UserEntityDto>();
        }
    }
}
