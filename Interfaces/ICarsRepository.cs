using ClientAppAPI.Models;

namespace ClientAppAPI.Interfaces
{
    public interface ICarsRepository
    {
        Task<List<Car>> GetAllAsync();
        Car? GetById(int id);
        Car Create(Car car);
        void Update(Car car);
        bool Delete(int id);
    }
}
