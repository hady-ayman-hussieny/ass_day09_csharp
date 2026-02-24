using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part02
{
    public class ArrayUtils
    {
        public static T[] ReverseArray<T>(T[] input)
        {
            if (input == null) return null;

            T[] reversed = new T[input.Length];
            int j = 0;

            for (int i = input.Length - 1; i >= 0; i--)
            {
                reversed[j] = input[i];
                j++;
            }

            return reversed;
        }
    }
}
