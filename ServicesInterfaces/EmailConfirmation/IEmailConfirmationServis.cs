using HM_webapi_7.Model;

namespace HM_webapi_7.ServicesInterfaces.EmailConfirmation
{
    public interface IEmailConfirmationServis
    {
        bool IssueCode(UserEntity user);
        EmailConfirmationResult Confirm(Guid userId, string code);
        EmailConfirmationResult Resend(Guid userId);
    }
}
