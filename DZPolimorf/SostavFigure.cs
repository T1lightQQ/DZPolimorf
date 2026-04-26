using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class SostavFigure
    {
        private Figure[] _arr;
        private int _count;

        public SostavFigure(int size)
        {
            _arr = new Figure[size];
            _count = 0;
        }

        public void Add(Figure f)
        {
            if (_count < _arr.Length)
            {
                _arr[_count] = f;
                _count++;
            }
        }

        public double Area()
        {
            double sum = 0;

            for (int i = 0; i < _count; i++)
            {
                sum += _arr[i].Area();
            }

            return sum;
        }
    }
}
