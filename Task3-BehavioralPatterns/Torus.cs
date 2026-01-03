using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public class Torus : IShape
    {
        public double bigRadius { get; set; }
        public double smallRadius { get; set; }

        public Torus(double bigRadius, double smallRadius)
        {
            this.bigRadius = bigRadius;
            this.smallRadius = smallRadius;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitTorus(this);
        }
    }
}
