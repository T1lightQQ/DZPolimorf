using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Ellipse : Figure
    {
        private double _a;
        private double _b;

        public Ellipse(double a, double b)
        {
            _a = a;
            _b = b;
        }

        public override double Area()
        {
            return Math.PI * _a * _b;
        }

        public override double Perim()
        {
            return Math.PI * (3 * (_a + _b) - Math.Sqrt((3 * _a + _b) * (_a + 3 * _b)));
        }
    }
}
