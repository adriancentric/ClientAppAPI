using ClientAppAPI.Models;

namespace ClientAppAPI.Interfaces;

public interface IUserRepository
{
    User? GetByUsername(string username);
    User Add(User user);
    User? GetById(int id);
}
