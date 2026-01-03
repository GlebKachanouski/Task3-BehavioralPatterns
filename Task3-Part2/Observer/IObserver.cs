using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Observer
{
    public interface IObserver
    {
        void Update(string message);
    }
}
