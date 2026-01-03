using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_BehavioralPatterns
{
    public interface IVisitor
    {
        void VisitSphere(Sphere sphere);
        void VisitParallelepiped(Parallelepiped parallelepiped);
        void VisitTorus(Torus torus);
        void VisitCube(Cube cube);
    }
}
