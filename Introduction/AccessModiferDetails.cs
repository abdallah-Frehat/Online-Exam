using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Introduction
{
    public class AccessModiferDetails : AccessModifier
    {
        public void Test()
        {
            //AccessModifier obj = new AccessModifier();
            //obj.PrintGender();
            //obj.PrintName();
            

            PrintName();
            PrintGender();
            PrintAge();


        }
    }
}
