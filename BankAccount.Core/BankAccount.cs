using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount.Core
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be a positive number.");
            }
            Balance += amount;
        }       


        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be a positive number.");
            }
            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds.");
            }
            Balance -= amount;
        }
    }
}
