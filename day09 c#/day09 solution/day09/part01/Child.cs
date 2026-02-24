using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public class Child : Parent
    {
        private double _salary;

        
        public sealed override double Salary
        {
            get => _salary;
            set => _salary = value;
        }

       
        public void DisplaySalary()
        {
            Console.WriteLine($"The Salary for this employee is: {Salary:C}");
        }
    }
}
