using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task1_CreationalPatterns.Part2.Factory;

namespace Task3_Part3.Observer
{
    public class Container
    {
        private readonly List<Car> _cars = new List<Car>();

        public void Add(Car car)
        {
            _cars.Add(car);

            Console.WriteLine($"New object was created: {car.GetType().Name}");

            car.PropertyChanged += (property, oldValue, newValue) =>
            {
                Console.WriteLine(
                    $"Property was changed: {property} \nChanges: {oldValue} → {newValue}"
                );
            };
        }

        public Car FindByName(string name)
        {
            foreach (var car in _cars)
            {
                if (car.Name == name)
                {
                    return car;
                }
            }
            return null;
        }
    }
}
