using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class VehicleFactory : ICarFactory
    {
        public Car CreateCar(string modelName)
        {
            switch (modelName.ToLower())
            {
                case "audi":
                    return new Vehicle
                    {
                        Name = "Audi",
                        Weight = 1350,
                        Length = 450,
                        MaxSpeed = 240,
                        WheelDrive = "front",
                        ClassType = "sedan",
                        Color = "black"
                    };

                case "honda":
                    return new Vehicle
                    {
                        Name = "Honda",
                        Weight = 1250,
                        Length = 430,
                        MaxSpeed = 220,
                        WheelDrive = "front",
                        ClassType = "hatchback",
                        Color = "silver"
                    };

                case "tesla":
                    return new Vehicle
                    {
                        Name = "Tesla",
                        Weight = 1600,
                        Length = 470,
                        MaxSpeed = 260,
                        WheelDrive = "back",
                        ClassType = "coupe",
                        Color = "red"
                    };

                default:
                    throw new ArgumentException("Unknown model");
            }
        }
    }
}
