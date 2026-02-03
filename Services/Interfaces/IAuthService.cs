using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IAuthService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
        Task<User?> AuthenticateAsync(string email, string password);
    }
}
