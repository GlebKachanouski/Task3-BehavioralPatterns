using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public class Visitor : IVisitor
    {
        public double volume { get; set; }

        public void VisitSphere(Sphere sphere)
        {
            volume = (4.0 / 3.0) * Math.PI * Math.Pow(sphere.radius, 3);
        }

        public void VisitParallelepiped(Parallelepiped p)
        {
            volume = p.A * p.B * p.C;
        }

        public void VisitTorus(Torus torus)
        {
            volume = 2 * Math.PI * Math.PI * torus.bigRadius * Math.Pow(torus.smallRadius, 2);
        }

        public void VisitCube(Cube cube)
        {
            volume = Math.Pow(cube.side, 3);
        }
    }
}
