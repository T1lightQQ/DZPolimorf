using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Trapecia : Figure
    {
        private double _a;
        private double _b;
        private double _c;
        private double _d;
        private double _h;

        public Trapecia(double a, double b, double c, double d, double h)
        {
            _a = a;
            _b = b;
            _c = c;
            _d = d;
            _h = h;
        }

        public override double Area()
        {
            return ((_a + _b) / 2) * _h;
        }

        public override double Perim()
        {
            return _a + _b + _c + _d;
        }
    }
}
