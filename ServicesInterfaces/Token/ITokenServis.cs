using HM_webapi_7.Model;

namespace HM_webapi_7.ServicesInterfaces.Token
{
    public interface ITokenServis
    {
        string GenerateToken(UserEntity user);
    }
}
