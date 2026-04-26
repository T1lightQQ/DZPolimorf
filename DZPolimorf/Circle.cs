using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Circle : Figure
    {
        private double _r;

        public Circle(double r)
        {
            _r = r;
        }

        public override double Area()
        {
            return 3.14 * _r * _r;
        }

        public override double Perim()
        {
            return 6.28 * _r;
        }
    }
}
