using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Part2.Observer
{
    public class ObjectEditor
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void CreateObject(string name)
        {
            Notify("Object created: " + name);
        }

        private void Notify(string message)
        {
            foreach (var obs in _observers)
            {
                obs.Update(message);
            }
        }
    }
}
