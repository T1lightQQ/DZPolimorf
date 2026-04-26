using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Square : Figure
    {
        private double _side;

        public Square(double side)
        {
            _side = side;
        }

        public override double Area()
        {
            return _side * _side;
        }

        public override double Perim()
        {
            return 4 * _side;
        }
    }
}
