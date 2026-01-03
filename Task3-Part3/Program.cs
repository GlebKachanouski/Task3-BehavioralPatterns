using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Task1_CreationalPatterns.Part2.Factory;
using Task3_Part3.Observer;

namespace Task3_Part3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Container cars = new Container();
            cars.Add(new Vehicle
            {
                Name = "Audi",
                Weight = 1350,
                Length = 450,
                MaxSpeed = 240,
                WheelDrive = "front",
                ClassType = "sedan",
                Color = "black"
            });

            cars.Add(new Vehicle
            {
                Name = "Honda",
                Weight = 1250,
                Length = 430,
                MaxSpeed = 220,
                WheelDrive = "front",
                ClassType = "hatchback",
                Color = "silver"
            });

            cars.Add(new Vehicle
            {
                Name = "Tesla",
                Weight = 1600,
                Length = 470,
                MaxSpeed = 260,
                WheelDrive = "back",
                ClassType = "coupe",
                Color = "red"
            });

            var car = cars.FindByName("Honda");
            car.MaxSpeed = 300;

            Console.ReadKey();
        }
    }
}
