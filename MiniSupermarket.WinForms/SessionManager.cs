using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string? Token { get; private set; }
        public static string? JwtToken => Token;
        public static string? Role { get; private set; }
        public static string? CurrentRole => Role;
        public static string? Username { get; private set; }
        public static bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);
        public static bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public static void StartSession(string token, string role, string username)
        {
            Token = token;
            Role = role;
            Username = username;
        }

        public static void ClearSession()
        {
            Token = null;
            Role = null;
            Username = null;
        }

        public static AuthenticationHeaderValue GetAuthorizationHeader()
        {
            string token = JwtToken ?? throw new InvalidOperationException("Bạn cần đăng nhập trước khi gọi API.");
            return new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
