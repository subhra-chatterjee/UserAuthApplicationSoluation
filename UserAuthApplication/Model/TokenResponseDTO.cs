namespace UserAuthApplication.Model
{
    public class TokenResponseDTO
    {
        public string?  RefreshToken { get; set; }
        public string? AccessToken { get; set; }
    }
}
