using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public interface IBankAccount
    {
        decimal Balance { get; }
        void Deposit(decimal amount);
    }
}
