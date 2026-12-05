namespace HM_webapi_7.ServicesInterfaces.EmailConfirmation
{
    public enum EmailConfirmationStatus
    {
        Success,
        UserNotFound,
        AlreadyConfirmed,
        CodeNotRequested,
        InvalidCode,
        CodeExpired,
        TooManyAttempts,
        ResendTooSoon,
        SendFailed
    }

    public class EmailConfirmationResult
    {
        public EmailConfirmationStatus Status { get; init; }
        public int? AttemptsLeft { get; init; }
        public int? RetryAfterSeconds { get; init; }
    }
}
