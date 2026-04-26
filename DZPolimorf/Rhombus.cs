using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Rhombus : Figure
    {
        private double _a;
        private double _h;

        public Rhombus(double a, double h)
        {
            _a = a;
            _h = h;
        }

        public override double Area()
        {
            return _a * _h;
        }

        public override double Perim()
        {
            return 4 * _a;
        }
    }
}
