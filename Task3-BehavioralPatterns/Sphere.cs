using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public class Sphere : IShape
    {
        public double radius { get; }

        public Sphere(double radius)
        {
            this.radius = radius;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitSphere(this);
        }
    }
}
