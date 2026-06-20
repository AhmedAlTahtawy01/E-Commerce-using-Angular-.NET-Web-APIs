using System.Threading.Tasks;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterDto registerDto);
        Task<TokenDto?> LoginAsync(LoginDto loginDto);
        Task<bool> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto);
        Task<TokenDto?> RefreshTokenAsync(TokenDto tokenDto);
        Task<UserProfileDto?> GetUserProfileAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UserProfileDto profileDto);
    }
}
