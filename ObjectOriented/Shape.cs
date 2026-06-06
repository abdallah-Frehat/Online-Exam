using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented
{
    public abstract class Shape
    {
        public abstract int Area();
       
        public void PrintSound()
        {

        }
    }

    public class Circle : Shape
    {
        public override int Area()
        {
            return 50;
        }

       

        public void PrintSound1()
        {

        }
    }
}
