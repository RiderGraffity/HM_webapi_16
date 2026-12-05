using HM_webapi_7.ModelDto;

namespace HM_webapi_7.ServicesInterfaces.Auth
{
    public interface IAuthServis
    {
        (RegisterStatus Status, AuthResponseDto? Response) Register(RegisterRequestDto request);
        AuthResponseDto? Login(LoginRequestDto request);
    }
}
