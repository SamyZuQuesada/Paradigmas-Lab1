using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Security;

namespace LibraryService.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly JwtSettings _jwtSettings;

        public AuthenticationService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }

        public async Task<User> AuthenticateAsync(string email, string password)
        {
            if (email == "admin@library.com" && password == "admin123")
            {
                return await Task.FromResult(new User
                {
                    Id = 1,
                    Email = email,
                    PasswordHash = "dummy_hash",
                    Role = "Admin"
                });
            }
            return await Task.FromResult<User>(null);
        }

        public string GenerateToken(User user)
        {
            return TokenGenerator.GenerateToken(user, _jwtSettings);
        }
    }
}
