using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Introduction
{
    public class AccessModifier
    {
        protected int x { set; get; }
        public void PrintName() // Different class with same project,(inheritance), through all projects within same solution
        {

        }

        private void PrintType() // Within same class
        {

        }

        protected void PrintAge() // Derived Class (inheritance)
        {

        }

        internal void PrintGender()  // Different class with same project,(inheritance), through same project (assembly)
        {

        }
    }
}
