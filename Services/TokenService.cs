namespace CastingCompany.Services
{
    public class TokenService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<string> GetTokenAsync()
        {
            string token = _httpContextAccessor.HttpContext?.Session.GetString("JWToken");
            return Task.FromResult(token); 
        }

        public void SaveToken(string token)
        {
            _httpContextAccessor.HttpContext?.Session.SetString("JWToken", token);
        }

        public void ClearToken()
        {
            _httpContextAccessor.HttpContext?.Session.Remove("JWToken");
        }
    }
}
