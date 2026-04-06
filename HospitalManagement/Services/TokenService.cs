using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace HospitalManagementSystem.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateToken(string username, string role)
        {
            // ✅ Read values safely
            var secretKey = _config["Jwt:SecretKey"];
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expiryMinutes = _config["Jwt:ExpiryMinutes"];

            // ✅ Validate config (prevents runtime crash)
            if (string.IsNullOrEmpty(secretKey))
                throw new Exception("JWT SecretKey is missing in appsettings.json");

            if (string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
                throw new Exception("JWT Issuer/Audience is missing");

            // ✅ Claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            // ✅ Key (safe)
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // ✅ Expiry from config (fallback = 60 mins)
            double minutes = 60;
            if (!string.IsNullOrEmpty(expiryMinutes))
            {
                double.TryParse(expiryMinutes, out minutes);
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(minutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}




//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using Microsoft.IdentityModel.Tokens;

//namespace HospitalManagementSystem.Services
//{
//    public class TokenService : ITokenService
//    {
//        private readonly IConfiguration _config;

//        public TokenService(IConfiguration config)
//        {
//            _config = config;
//        }

//        public string CreateToken(string username, string role)
//        {
//            var claims = new[]
//            {
//                new Claim(ClaimTypes.Name, username),
//                new Claim(ClaimTypes.Role, role)
//            };

//            var key = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"])
//            );

//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(
//                issuer: _config["Jwt:Issuer"],
//                audience: _config["Jwt:Audience"],
//                claims: claims,
//                expires: DateTime.Now.AddHours(2),
//                signingCredentials: creds
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//    }
//}