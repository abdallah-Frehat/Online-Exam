using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Overload obj = new Overload();
            obj.Sum(10, 5);



            Override obj2 = new Override();
            obj2.PrintName();

            Child obj3 = new Child();
            obj3.PrintName();


            Override obj4 = new Child();
            obj4.PrintName();


            CarDetails obj5 = new CarDetails();
            obj5.PrintCarManufacture();

            ICar obj6 = new CarDetails();
            obj6.PrintCarColor();


            

        }
    }
}
