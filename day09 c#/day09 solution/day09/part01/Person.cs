using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        
        public Department Dept { get; set; }

        public void PrintDetails()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Department: {Dept}");
        }
    }
}
