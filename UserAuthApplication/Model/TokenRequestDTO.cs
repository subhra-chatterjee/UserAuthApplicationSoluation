namespace UserAuthApplication.Model
{
    public class TokenRequestDTO
    {
        public Guid UserId { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }
}
