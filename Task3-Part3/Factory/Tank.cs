using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_CreationalPatterns.Part2.Factory
{
    class Tank : Car
    {
        private int _projectileCaliber;
        public int ProjectileCaliber
        {
            get => _projectileCaliber;
            set
            {
                var oldValue = _projectileCaliber;
                _projectileCaliber = value;
                Notify(nameof(ProjectileCaliber), oldValue, value);
            }
        }

        private int _shotsPerMinute;
        public int ShotsPerMinute
        {
            get => _shotsPerMinute;
            set
            {
                var oldValue = _shotsPerMinute;
                _shotsPerMinute = value;
                Notify(nameof(ShotsPerMinute), oldValue, value);
            }
        }

        private int _crewSize;
        public int CrewSize
        {
            get => _crewSize;
            set
            {
                var oldValue = _crewSize;
                _crewSize = value;
                Notify(nameof(CrewSize), oldValue, value);
            }
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"[Tank] {Name}, {Length}mm, {Weight}kg, {MaxSpeed}km/h, caliber {ProjectileCaliber}mm, {ShotsPerMinute} shots/min, crew size: {CrewSize}");
        }
    }
}
