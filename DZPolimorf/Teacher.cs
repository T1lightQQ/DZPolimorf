using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Teacher : People
    {
        private int _old;
        private int _lvl;
        private double _mrot;

        public Teacher(string name, int age, int old, int lvl, double mrot)
            : base(name, age)
        {
            _old = old;
            _lvl = lvl;
            _mrot = mrot;
        }

        public override string Info()
        {
            return $"{base.Info()}, Стаж: {_old}, Уровень: {_lvl}";
        }

        public double Salary()
        {
            return _mrot + (_old * 500) + (_lvl * 900);
        }
    }
}
