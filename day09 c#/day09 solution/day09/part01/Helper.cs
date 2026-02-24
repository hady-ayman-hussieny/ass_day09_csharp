using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    #region problem10
    //public static class Helper2<T>
    //{
    //    public static int SearchArray(T[] array, T target)
    //    {
    //        for (int i = 0; i < array.Length; i++)
    //        {
    //            if (array[i].Equals(target))
    //            {
    //                return i;
    //            }
    //        }
    //        return -1;
    //    }
    //} 
    #endregion


    #region problem11
    //public static class Helper
    //{
    //    public static T Max<T>(T val1, T val2) where T : IComparable<T>
    //    {
    //        return val1.CompareTo(val2) > 0 ? val1 : val2;
    //    }


    //}
    #endregion

    #region problem12
    //public static class Helper2<T>
    //{
    //    public static void ReplaceArray(T[] array, T oldValue, T newValue)
    //    {
    //        var comparer = EqualityComparer<T>.Default;

    //        for (int i = 0; i < array.Length; i++)
    //        {
    //            if (comparer.Equals(array[i], oldValue))
    //            {
    //                array[i] = newValue;
    //            }
    //        }
    //    }

    //    public static void PrintArray(T[] array)
    //    {
    //        Console.WriteLine(string.Join(", ", array));
    //    }
    //}
    #endregion

    #region problem14
    public static class Helper2
    {
        public static List<Employee> SearchByDepartment(Employee[] employees, Department targetDept)
        {
            List<Employee> results = new List<Employee>();

            foreach (var emp in employees)
            {
                if (emp.Dept.Equals(targetDept))
                {
                    results.Add(emp);
                }
            }
            return results;
        }
    }
    #endregion
}
