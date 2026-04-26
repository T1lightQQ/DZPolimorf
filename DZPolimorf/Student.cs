using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZPolimorf
{
    class Student : People
    {
        private int _curse;
        private string _group;

        public Student(string name, int age, int curse, string group)
            : base(name, age)
        {
            _curse = curse;
            _group = group;
        }

        public override string Info()
        {
            return $"{base.Info()}, Курс: {_curse}, Группа: {_group}";
        }
    }
}
