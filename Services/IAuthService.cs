using TicketManagementAPI.Models;
using TicketManagementAPI.Models.DTOs;

namespace TicketManagementAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginDTO loginDto);
        Task<UserDTO> RegisterAsync(CreateUserDTO createUserDto);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}
