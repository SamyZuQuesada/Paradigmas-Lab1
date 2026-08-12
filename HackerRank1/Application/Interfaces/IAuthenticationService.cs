using System.Threading.Tasks;
using LibraryService.Domain.Entities;

namespace LibraryService.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<User> AuthenticateAsync(string email, string password);
        string GenerateToken(User user);
    }
}
