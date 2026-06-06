using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOriented
{
    public class CarDetails : ICar
    {
        public void PrintCarModel()
        {

        }

        public void PrintCarType()
        {

        }

        public string PrintCarColor()
        {
            return "Blue";
        }

        public double PrintCarPrice()
        {
            return 15000.00;
        }

        public string PrintCarManufacture()
        {
            return "Japan";
        }
    }
}
