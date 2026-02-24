using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day09.part01
{
    public class Processor
    {
        public static void ResetAccount<T>(T account) where T : IBankAccount, new()
        {
            Console.WriteLine($"Current Balance: {account.Balance}");
            account.Deposit(100);
            Console.WriteLine($"New Balance: {account.Balance}");
        }
    }
}
