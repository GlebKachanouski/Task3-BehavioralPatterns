using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class Vehicle : Car
    {
        private string _wheelDrive;
        public string WheelDrive
        {
            get => _wheelDrive;
            set
            {
                var oldValue = _wheelDrive;
                _wheelDrive = value;
                Notify(nameof(WheelDrive), oldValue, value);
            }
        }

        private string _classType;
        public string ClassType
        {
            get => _classType;
            set
            {
                var oldValue = _classType;
                _classType = value;
                Notify(nameof(ClassType), oldValue, value);
            }
        }

        private string _color;
        public string Color
        {
            get => _color;
            set
            {
                var oldValue = _color;
                _color = value;
                Notify(nameof(Color), oldValue, value);
            }
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"[Vehicle] {Name}, {Length}mm, {Weight}kg, {MaxSpeed}km/h, {ClassType}, {Color}, {WheelDrive}-wheel drive");
        }
    }
}
