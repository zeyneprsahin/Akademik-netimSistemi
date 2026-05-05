using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Application.Interfaces;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<AppUser> _passwordHasher;

        public AuthService(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<AppUser>();
        }

        public async Task<bool> RegisterAsync(AppUser user, string password)
        {
            var existingUser = await _context.AppUsers
                .FirstOrDefaultAsync(x => x.UserName == user.UserName || x.Email == user.Email);

            if (existingUser != null)
                return false;

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            await _context.AppUsers.AddAsync(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AppUser?> LoginAsync(string userName, string password)
        {
            var user = await _context.AppUsers
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserName == userName);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            return user;
        }
    }
}