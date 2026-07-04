using ClientAppAPI.Models;
using ClientAppAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientAppAPI.Controllers;

// This controller exposes HTTP endpoints for working with cars.
// It does not contain storage logic itself.
// Instead, it delegates the actual work to CarsService.
[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    // The service is injected by ASP.NET Core dependency injection.
    // This keeps the controller thin and focused on HTTP concerns.
    private readonly CarsService _carsService;

    public CarsController(CarsService carsService)
    {
        _carsService = carsService;
    }

    // GET: /api/cars
    // Returns all cars from the service.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Car>>> GetAllCars()
    {
        return Ok(await _carsService.GetAllCars());
    }

    // GET: /api/cars/5
    // Returns a single car by id.
    // If no car exists with that id, we return 404 Not Found.
    [HttpGet("{id:int}")]
    public ActionResult<Car> GetCarById(int id)
    {
        var car = _carsService.GetCarById(id);

        if (car is null)
        {
            return NotFound();
        }

        return Ok(car);
    }

    // POST: /api/cars
    // Creates a new car in the in-memory list.
    // The service assigns a new Id, so the client does not need to provide one.
    // CreatedAtAction returns HTTP 201 and includes the URL of the newly created resource.
    [HttpPost]
    public ActionResult<Car> CreateCar([FromBody] Car car)
    {
        var createdCar = _carsService.AddCar(car);

        return CreatedAtAction(nameof(GetCarById), new { id = createdCar.Id }, createdCar);
    }

    // PUT: /api/cars/5
    // Updates the existing car with the provided values.
    // We use UpdateCarRequest so the client can send only the fields it wants to change.
    [HttpPut("{id:int}")]
    public ActionResult<Car> UpdateCar(int id, [FromBody] UpdateCarRequest request)
    {
        var updatedCar = _carsService.UpdateCar(id, request);

        if (updatedCar is null)
        {
            return NotFound();
        }

        return Ok(updatedCar);
    }

    // DELETE: /api/cars/5
    // Only users with the Admin role are allowed to delete cars.
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public IActionResult DeleteCar(int id)
    {
        var deleted = _carsService.DeleteCar(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}