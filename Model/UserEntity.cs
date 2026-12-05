namespace HM_webapi_7.Model
{
    public class UserEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsEmailConfirmed { get; set; }
        public string? EmailConfirmationCodeHash { get; set; }
        public DateTime? EmailConfirmationCodeExpiresAt { get; set; }
        public int EmailConfirmationFailedAttempts { get; set; }
        public DateTime? EmailConfirmationLastSentAt { get; set; }

        public UserEntity(string username, string email, string passwordHash)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
        }
    }
}
