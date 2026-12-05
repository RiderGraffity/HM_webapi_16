namespace HM_webapi_7.ServicesInterfaces.Email
{
    public interface IEmailServis
    {
        bool SendConfirmationCode(string email, string code);
    }
}
