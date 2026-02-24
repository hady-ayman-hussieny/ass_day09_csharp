using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    #region problem 05
    //public class Utility
    //{

    //    public static double CalculatePerimeter(double length, double width)
    //    {
    //        return (length + width) * 2;
    //    }
    //} 
    #endregion


    #region problem08
    public static class Utility
    {

        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }


        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    } 
    #endregion
}
