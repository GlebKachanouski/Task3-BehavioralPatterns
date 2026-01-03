using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public class Cube : IShape
    {
        public double side { get; set; }

        public Cube(double side)
        {
            this.side = side;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.VisitCube(this);
        }
    }
}
