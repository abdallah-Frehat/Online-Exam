using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented
{
    public class Override
    {
        public virtual  string PrintName()
        {
            return "Ahmad Saleh";
        }
    }

    public class Child : Override
    {
        public override string PrintName()
        {
            return "Ahmad Saleh Child Class";
        }
    }
}
