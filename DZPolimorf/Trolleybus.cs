using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Trolleybus : Transport
    {
        private double _battery;

        public Trolleybus(string num, int cap, double speed, double battery)
            : base(num, cap, speed)
        {
            _battery = battery;
        }

        public override string Info()
        {
            return $"{base.Info()}, Аккумулятор: {_battery} кВт";
        }

        public double Distance()
        {
            return (_battery / 200.0) * 70.0;
        }
    }
}
