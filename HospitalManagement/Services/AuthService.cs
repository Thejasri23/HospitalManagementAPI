using System.Collections.Generic;
using System.Linq;

namespace HospitalManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;

        // Temporary in-memory user list
        private static List<(string Username, string Password, string Role)> users
            = new List<(string, string, string)>
            {
                ("admin", "1234", "Admin") // default user
            };

        public AuthService(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        // ✅ LOGIN
        public string Login(string username, string password)
        {
            var user = users.FirstOrDefault(u =>
                u.Username == username && u.Password == password);

            if (user.Username == null)
                return string.Empty; // FIX: avoid null warning

            return _tokenService.CreateToken(user.Username, user.Role);
        }

        // ✅ REGISTER
        public bool Register(string username, string password, string role)
        {
            // Check if user already exists
            if (users.Any(u => u.Username == username))
                return false;

            users.Add((username, password, role));
            return true;
        }
    }
}