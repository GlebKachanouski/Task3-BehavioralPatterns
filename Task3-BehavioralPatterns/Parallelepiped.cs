using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public class Parallelepiped : IShape
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Parallelepiped(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitParallelepiped(this);
        }
    }
}
