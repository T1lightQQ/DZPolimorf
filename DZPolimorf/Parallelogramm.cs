using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Parallelogram : Figure
    {
        private double _a;
        private double _b;
        private double _h;

        public Parallelogram(double a, double b, double h)
        {
            _a = a;
            _b = b;
            _h = h;
        }

        public override double Area()
        {
            return _a * _h;
        }

        public override double Perim()
        {
            return 2 * (_a + _b);
        }
    }
}
