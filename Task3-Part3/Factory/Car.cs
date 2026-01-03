using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    public abstract class Car
    {
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                var oldValue = _name;
                _name = value;
                Notify(nameof(Name), oldValue, value);
            }
        }

        private float _weight;
        public float Weight
        {
            get => _weight;
            set
            {
                var oldValue = _weight;
                _weight = value;
                Notify(nameof(Weight), oldValue, value);
            }
        }

        private int _length;
        public int Length
        {
            get => _length;
            set
            {
                var oldValue = _length;
                _length = value;
                Notify(nameof(Length), oldValue, value);
            }
        }

        private int _maxSpeed;
        public int MaxSpeed
        {
            get => _maxSpeed;
            set
            {
                var oldValue = _maxSpeed;
                _maxSpeed = value;
                Notify(nameof(MaxSpeed), oldValue, value);
            }
        }

        public event Action<string, object, object> PropertyChanged;

        protected void Notify(string propertyName, object oldValue, object newValue)
        {
            PropertyChanged?.Invoke(propertyName, oldValue, newValue);
        }

        public abstract void ShowInfo();
    }
}
