using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part02
{
    public class SwapHelper
    {
        public static void SwapElements<T>(T[] array, int index1, int index2)
        {
            if (array == null) return;

            if (index1 >= 0 && index1 < array.Length && index2 >= 0 && index2 < array.Length)
            {
                T temp = array[index1];
                array[index1] = array[index2];
                array[index2] = temp;
            }
            else
            {
                Console.WriteLine("خطأ: الفهارس خارج نطاق المصفوفة.");
            }
        }
    }
}
