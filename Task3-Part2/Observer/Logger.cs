using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Observer
{
    public class Logger : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"LOG: {message}");
        }
    }
}
