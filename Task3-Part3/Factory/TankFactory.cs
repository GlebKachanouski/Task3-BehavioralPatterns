using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class TankFactory : ICarFactory
    {
        public Car CreateCar(string modelName)
        {
            switch (modelName.ToLower())
            {
                case "tiger":
                    return new Tank
                    {
                        Name = "Tiger",
                        Weight = 50000,
                        Length = 960,
                        MaxSpeed = 40,
                        ProjectileCaliber = 90,
                        ShotsPerMinute = 7,
                        CrewSize = 5
                    };

                case "merkava":
                    return new Tank
                    {
                        Name = "Merkava",
                        Weight = 55000,
                        Length = 990,
                        MaxSpeed = 70,
                        ProjectileCaliber = 120,
                        ShotsPerMinute = 6,
                        CrewSize = 4
                    };

                case "abrams":
                    return new Tank
                    {
                        Name = "Abrams",
                        Weight = 62000,
                        Length = 10,
                        MaxSpeed = 67,
                        ProjectileCaliber = 120,
                        ShotsPerMinute = 6,
                        CrewSize = 4
                    };

                default:
                    throw new ArgumentException("Unknown model");
            }
        }
    }
}
