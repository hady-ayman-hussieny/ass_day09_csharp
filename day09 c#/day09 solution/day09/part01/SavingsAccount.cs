using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public class SavingsAccount : IBankAccount
    {
        public decimal Balance { get; private set; }
        public void Deposit(decimal amount) => Balance += amount;
    }
}
