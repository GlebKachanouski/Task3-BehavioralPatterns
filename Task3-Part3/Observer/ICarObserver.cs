using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task1_CreationalPatterns.Part2.Factory;

namespace Task3_Part3.Observer
{
    public interface ICarObserver
    {
        void OnPropertyChanged(Car car, string propertyName, object oldValue, object newValue);
    }
}
