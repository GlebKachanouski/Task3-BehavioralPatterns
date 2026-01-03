using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape[] shapes =
            {
                new Sphere(5),
                new Parallelepiped(2, 3, 4),
                new Torus(6, 2),
                new Cube(3)
            };

            foreach (var shape in shapes)
            {
                var visitor = new Visitor();
                shape.Accept(visitor);

                Console.WriteLine("Volume: " + visitor.volume);
            }

            Console.ReadKey();
        }
    }
}
