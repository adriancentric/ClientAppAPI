using ClientAppAPI.Models;
using ClientAppAPI.Repositories;

namespace ClientAppAPI.Services;

// This service contains the application logic for managing cars.
// It uses CarsRepository for data access instead of storing the list itself.
public class CarsService
{
    private readonly CarsRepository _carsRepository;

    public CarsService(CarsRepository carsRepository)
    {
        _carsRepository = carsRepository;
    }

    // Returns all cars ordered by brand and then by model.
    public async Task<IEnumerable<Car>> GetAllCars()
    {
        var cars = await _carsRepository.GetAllAsync();

        return cars
            .OrderBy(car => car.Brand)
            .ThenBy(car => car.Model)
            .ToList();
    }

    // Searches the repository for a car with the given id.
    public Car? GetCarById(int id)
    {
        return _carsRepository.GetById(id);
    }

    // Updates only the values provided in UpdateCarRequest.
    public Car? UpdateCar(int id, UpdateCarRequest request)
    {
        var car = _carsRepository.GetById(id);

        if (car is null)
        {
            return null;
        }

        if (request.Id.HasValue)
        {
            car.Id = request.Id.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Brand))
        {
            car.Brand = request.Brand;
        }

        if (!string.IsNullOrWhiteSpace(request.Model))
        {
            car.Model = request.Model;
        }

        if (request.Year.HasValue)
        {
            car.Year = request.Year.Value;
        }

        if (request.Price.HasValue)
        {
            car.Price = request.Price.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Color))
        {
            car.Color = request.Color;
        }

        _carsRepository.Update(car);

        return car;
    }

    // Deletes a car by id.
    public bool DeleteCar(int id)
    {
        return _carsRepository.Delete(id);
    }

    // Adds a new car through the repository.
    public Car AddCar(Car car)
    {
        var newCar = new Car
        {
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Color = car.Color
        };

        return _carsRepository.Create(newCar);
    }
}