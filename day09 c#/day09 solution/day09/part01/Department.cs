using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{

    #region problem03
    //public enum Department
    //{
    //    HR,
    //    IT,
    //    Finance,
    //    Marketing
    //} 
    #endregion


    #region problem14
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        public Department(int id, string name)
        {
            DeptId = id;
            DeptName = name;
        }

        public override bool Equals(object obj)
        {
            if (obj is Department other)
                return this.DeptId == other.DeptId;
            return false;
        }

        public override int GetHashCode() => DeptId.GetHashCode();

        public override string ToString() => DeptName;
    }
    #endregion
}
