using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Transport
    {
        private string _num;
        private int _count;
        private double _speed;

        public Transport(string num, int count, double speed)
        {
            _num = num;
            _count = count;
            _speed = speed;
        }

        public virtual string Info()
        {
            return $"Номер: {_num}, Вместимость: {_count}, Скорость: {_speed}";
        }
    }
}
