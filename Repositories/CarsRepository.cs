using ClientAppAPI.Models;

namespace ClientAppAPI.Repositories
{
    public class CarsRepository
    {
        // This is our temporary in-memory data source.
        // "readonly" means the _cars field cannot point to a different list later,
        // but we can still add, remove, and update items inside the list.
        // In a real application, this data would usually come from a database.
        private readonly List<Car> _cars =
            [
                new Car { Id = 1, Brand = "BMW", Model = "116i", Year = 2019, Price = 21900m, Color = "White" },
            new Car { Id = 2, Brand = "BMW", Model = "118d", Year = 2020, Price = 23900m, Color = "Black" },
            new Car { Id = 3, Brand = "BMW", Model = "120i", Year = 2021, Price = 26400m, Color = "Blue" },
            new Car { Id = 4, Brand = "BMW", Model = "218i Gran Coupe", Year = 2022, Price = 28900m, Color = "Grey" },
            new Car { Id = 5, Brand = "BMW", Model = "320i", Year = 2023, Price = 42000m, Color = "Black" },
            new Car { Id = 6, Brand = "BMW", Model = "330e", Year = 2024, Price = 47900m, Color = "White" },
            new Car { Id = 7, Brand = "BMW", Model = "520d", Year = 2022, Price = 51800m, Color = "Silver" },
            new Car { Id = 8, Brand = "BMW", Model = "X1 sDrive18i", Year = 2023, Price = 38900m, Color = "Red" },
            new Car { Id = 9, Brand = "BMW", Model = "X3 xDrive20d", Year = 2024, Price = 58400m, Color = "Dark Blue" },
            new Car { Id = 10, Brand = "BMW", Model = "X5 xDrive30d", Year = 2024, Price = 79200m, Color = "Carbon Black" },

            new Car { Id = 11, Brand = "Audi", Model = "A1 Sportback", Year = 2019, Price = 20900m, Color = "Yellow" },
            new Car { Id = 12, Brand = "Audi", Model = "A3 Sportback", Year = 2020, Price = 27800m, Color = "White" },
            new Car { Id = 13, Brand = "Audi", Model = "A4", Year = 2022, Price = 39500m, Color = "White" },
            new Car { Id = 14, Brand = "Audi", Model = "A5 Coupe", Year = 2021, Price = 43700m, Color = "Black" },
            new Car { Id = 15, Brand = "Audi", Model = "A6", Year = 2023, Price = 56900m, Color = "Grey" },
            new Car { Id = 16, Brand = "Audi", Model = "Q2", Year = 2022, Price = 31800m, Color = "Orange" },
            new Car { Id = 17, Brand = "Audi", Model = "Q3", Year = 2023, Price = 41200m, Color = "Blue" },
            new Car { Id = 18, Brand = "Audi", Model = "Q5", Year = 2024, Price = 54800m, Color = "Silver" },
            new Car { Id = 19, Brand = "Audi", Model = "Q7", Year = 2024, Price = 76800m, Color = "Mythos Black" },
            new Car { Id = 20, Brand = "Audi", Model = "e-tron GT", Year = 2024, Price = 104900m, Color = "Daytona Grey" },

            new Car { Id = 21, Brand = "Mercedes", Model = "A 180", Year = 2019, Price = 23400m, Color = "White" },
            new Car { Id = 22, Brand = "Mercedes", Model = "A 200", Year = 2020, Price = 25900m, Color = "Black" },
            new Car { Id = 23, Brand = "Mercedes", Model = "C 200", Year = 2024, Price = 46000m, Color = "Silver" },
            new Car { Id = 24, Brand = "Mercedes", Model = "C 300", Year = 2023, Price = 51200m, Color = "Blue" },
            new Car { Id = 25, Brand = "Mercedes", Model = "E 220 d", Year = 2022, Price = 55800m, Color = "Grey" },
            new Car { Id = 26, Brand = "Mercedes", Model = "CLA 200", Year = 2021, Price = 37100m, Color = "Red" },
            new Car { Id = 27, Brand = "Mercedes", Model = "GLA 200", Year = 2023, Price = 39800m, Color = "Mountain Grey" },
            new Car { Id = 28, Brand = "Mercedes", Model = "GLC 220 d", Year = 2024, Price = 61400m, Color = "Black" },
            new Car { Id = 29, Brand = "Mercedes", Model = "GLE 300 d", Year = 2024, Price = 78900m, Color = "White" },
            new Car { Id = 30, Brand = "Mercedes", Model = "EQE 350", Year = 2024, Price = 86200m, Color = "Selenite Grey" }
        ];

        private static int _nextId = 31;

        public async Task<List<Car>> GetAllAsync()
        {
            await Task.Delay(100); // Simulate async operation
            return _cars;
        }

        public Car? GetById(int id)
        {
            return _cars.FirstOrDefault(c => c.Id == id);
        }

        public Car Create(Car car)
        {
            car.Id = _nextId++;
            _cars.Add(car);

            return car;
        }

        public void Update(Car car)
        {
            // The object is modified through reference, so no need to do anything here.
        }

        public bool Delete(int id)
        {
            var car = _cars.FirstOrDefault(c => c.Id == id);
            if (car is null)
                return false;

            _cars.Remove(car);

            return true;
        }
    }
}
