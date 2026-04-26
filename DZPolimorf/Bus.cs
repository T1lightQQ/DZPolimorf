using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Bus : Transport
    {
        private double _tank;

        public Bus(string num, int cap, double speed, double tank)
            : base(num, cap, speed)
        {
            _tank = tank;
        }

        public override string Info()
        {
            return $"{base.Info()}, Бак: {_tank} л";
        }

        public double Distance()
        {
            return (_tank / 20.0) * 25.0;
        }
    }
}
