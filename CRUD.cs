using System.Collections.Generic;
using System.Linq;

namespace Assignment_10._3
{
    class CRUD
    {
        public void AddRecord(Car car)
        {
            using (var entities = new CarsEntities())
            {
                entities.Cars.Add(car);
                entities.SaveChanges();
            }
        }

        public bool DeleteRecord(string vin)
        {
            using (var entities = new CarsEntities())
            {
                var car = entities.Cars.Find(vin);
                if (car == null) return false;
                entities.Cars.Remove(car);
                entities.SaveChanges();
                return true;
            }
        }

        public ICollection<Car> GetAll()
        {
            using (var entities = new CarsEntities())
            {
                return entities.Cars.AsNoTracking().ToList();
            }
        }

        public bool UpdateRecord(string vin, Car car)
        {
            using (var entities = new CarsEntities())
            {
                var existing = entities.Cars.Find(vin);
                if (existing == null) return false;
                existing.Make = car.Make;
                existing.Model = car.Model;
                existing.Year = car.Year;
                existing.Price = car.Price;
                entities.SaveChanges();
                return true;
            }
        }
    }
}
