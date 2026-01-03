using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    interface ICarFactory
    {
       Car CreateCar(string modelName);
    }
}
