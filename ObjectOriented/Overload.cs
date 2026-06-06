using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented
{
    public class Overload
    {
        public int Sum(int x, int y)
        {
            return x + y;
        }

     
        public int Sum(int x , int y, int z)
        {
            return x + y + z;
        }

        public int Sum (int x, double y)
        {
            return x + Convert.ToInt32(y); 
        }

        public int Sum(double x, int y)
        {
            return y + Convert.ToInt32(x);
        }


        internal int Sum(int x, int y, double z)
        {
            return x + y;
        }


        public string Sum1(int x, int y)
        {
            return "ahmad";
        }


    }
}
