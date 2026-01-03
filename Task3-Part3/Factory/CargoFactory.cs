using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class CargoFactory : ICarFactory
    {
        public Car CreateCar(string modelName)
        {
            switch (modelName.ToLower())
            {
                case "man":
                    return new Cargo
                    {
                        Name = "Man",
                        Weight = 8000,
                        Length = 950,
                        MaxSpeed = 160,
                        Tonnage = 20,
                        GasTankVolume = 600,
                        AxlesAmount = 4
                    };

                case "volvo":
                    return new Cargo
                    {
                        Name = "Volvo",
                        Weight = 9000,
                        Length = 1000,
                        MaxSpeed = 150,
                        Tonnage = 25,
                        GasTankVolume = 700,
                        AxlesAmount = 5
                    };

                case "scania":
                    return new Cargo
                    {
                        Name = "Scania",
                        Weight = 7500,
                        Length = 880,
                        MaxSpeed = 140,
                        Tonnage = 15,
                        GasTankVolume = 500,
                        AxlesAmount = 3
                    };

                default:
                    throw new ArgumentException("Unknown model");
            }
        }
    }
}
