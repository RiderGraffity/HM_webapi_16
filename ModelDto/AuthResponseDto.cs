namespace HM_webapi_7.ModelDto
{
    public class AuthResponseDto
    {
        public UserEntityDto User { get; set; } = null!;
        public string Token { get; set; } = string.Empty;
    }
}
