using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    #region question08
    //public class Employee
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }

    //    public Employee(int id, string name)
    //    {
    //        Id = id;
    //        Name = name;
    //    }
    //    public override bool Equals(object obj)
    //    {
    //        if (obj == null || !(obj is Employee))
    //            return false;

    //        Employee other = (Employee)obj;
    //        return this.Id == other.Id; 
    //    }

    //    public override int GetHashCode()
    //    {
    //        return Id.GetHashCode();
    //    }
    //} 
    #endregion


    #region problem14
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department Dept { get; set; } // الخاصية الجديدة

        public Employee(int id, string name, Department dept)
        {
            Id = id;
            Name = name;
            Dept = dept;
        }

        public override string ToString() => $"[ID: {Id}, Name: {Name}, Dept: {Dept}]";
    } 
    #endregion
}
