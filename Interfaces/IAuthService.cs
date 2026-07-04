
using ClientAppAPI.Models;

namespace ClientAppAPI.Interfaces
{
    public interface IAuthService
    {
        AuthResponse? Register(RegisterRequest request);
        AuthResponse? Login(LoginRequest request);
        AuthResponse? Refresh();
        bool Logout(string username);
    }
}
