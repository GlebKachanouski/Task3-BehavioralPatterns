using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task1_CreationalPatterns.Part2.Factory;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class GarageManager
    {
        private static List<Car> cars = new List<Car>();
        public static void Add(Car car) => cars.Add(car);

        public static void Remove(int index)
        {
            if (index >= 0 && index < cars.Count)
            {
                cars.RemoveAt(index);
                Console.Clear();
                Console.WriteLine("Object was deleted");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Wrong index");
            }
        }

        public static void ShowAll()
        {
            if (cars.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("List is empty");
                return;
            }
            Console.Clear();
            Console.WriteLine("\nList of created objects:");
            for (int i = 0; i < cars.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                cars[i].ShowInfo();
            }
        }

        static void CreateCarMenu()
        {
            Console.WriteLine("\nChoose type:");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Cargo");
            Console.WriteLine("3. Tank");

            string typeChoice = Console.ReadLine();
            ICarFactory factory;
            switch (typeChoice)
            {
                case "1": factory = new VehicleFactory(); break;
                case "2": factory = new CargoFactory(); break;
                case "3": factory = new TankFactory(); break;
                default: factory = null; break;
            };

            if (factory == null)
            {
                Console.Clear();
                Console.WriteLine("Wrong type");
                return;
            }
            Console.Clear();
            Console.Write("Enter model: ");
            string model = Console.ReadLine();

            try
            {
                var car = factory.CreateCar(model);
                Add(car);
                Console.Clear();
                Console.WriteLine("Object added");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void Part2_Run()
        {
            while (true)
            {
                Console.WriteLine("\n\n1. Add object");
                Console.WriteLine("2. Show all objects");
                Console.WriteLine("3. Delete object");
                Console.WriteLine("0. Exit\n");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateCarMenu();
                        break;
                    case "2":
                        ShowAll();
                        break;
                    case "3":
                        Console.Write("Enter index: ");
                        if (int.TryParse(Console.ReadLine(), out int index))
                            Remove(index - 1);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Incorrect choise");
                        break;
                }
            }
        }
    }
}

