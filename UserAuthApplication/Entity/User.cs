namespace UserAuthApplication.Entity
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }=string.Empty;
        public string PasswordHash { get; set; }=string.Empty;
        public string Roles { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
