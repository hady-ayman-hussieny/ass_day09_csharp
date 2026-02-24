using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public struct CircleStruct
    {
        public double Radius { get; set; }
        public string Color { get; set; }

        public CircleStruct(double radius, string color)
        {
            Radius = radius;
            Color = color;
        }

        public static bool operator ==(CircleStruct c1, CircleStruct c2) => c1.Equals(c2);
        public static bool operator !=(CircleStruct c1, CircleStruct c2) => !c1.Equals(c2);
    }
}
