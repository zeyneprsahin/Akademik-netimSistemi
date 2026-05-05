using YönetimSistemi.Domain.Entities;

namespace YönetimSistemi.Application.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(AppUser user, string password);
        Task<AppUser?> LoginAsync(string userName, string password);
    }
}