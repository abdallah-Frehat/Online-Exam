using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    public class Class1 : Introduction.AccessModifier
    {
        public void Test()
        {
            Introduction.AccessModifier obj = new Introduction.AccessModifier();
            obj.PrintName();



            PrintAge();
        }
    }
}
