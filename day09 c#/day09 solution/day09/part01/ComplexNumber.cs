using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real = 0, double imaginary = 0)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
        {
            double realPart = (c1.Real * c2.Real) - (c1.Imaginary * c2.Imaginary);
            double imagPart = (c1.Real * c2.Imaginary) + (c1.Imaginary * c2.Real);

            return new ComplexNumber(realPart, imagPart);
        }
        public override string ToString()
        {
            return $"{Real} + {Imaginary}i";
        }
    }
}
