using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;

namespace LibraryService.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            if (email == "admin" && password == "1234")
            {
                return await Task.FromResult<User?>(new User { Id = 1, Email = email, Password = password, Role = "admin" });
            }

            return await Task.FromResult<User?>(null);
        }
    }
}
