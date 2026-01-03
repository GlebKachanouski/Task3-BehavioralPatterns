using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class Cargo : Car
    {
        private int _tonnage;
        public int Tonnage
        {
            get => _tonnage;
            set
            {
                var oldValue = _tonnage;
                _tonnage = value;
                Notify(nameof(Tonnage), oldValue, value);
            }
        }

        private int _gasTankVolume;
        public int GasTankVolume
        {
            get => _gasTankVolume;
            set
            {
                var oldValue = _gasTankVolume;
                _gasTankVolume = value;
                Notify(nameof(GasTankVolume), oldValue, value);
            }
        }

        private int _axlesAmount;
        public int AxlesAmount
        {
            get => _axlesAmount;
            set
            {
                var oldValue = _axlesAmount;
                _axlesAmount = value;
                Notify(nameof(AxlesAmount), oldValue, value);
            }
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Cargo] {Name}, {Length}mm, {Weight}kg, {MaxSpeed}km/h, {Tonnage} tons, {GasTankVolume} liters, {AxlesAmount} axels");
        }
    }
}
