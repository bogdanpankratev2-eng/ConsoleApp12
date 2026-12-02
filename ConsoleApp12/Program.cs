using System;
using BankAccountDemo.Models;
using BankAccountDemo;
namespace BankAccountDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BankAccount.InterestRate = 0.05;

            BankAccount account1 = new BankAccount( 1000m);
            BankAccount account2 = new BankAccount(5000m);

            account1.ApplyInterest();
            account2.ApplyInterest();

            Console.WriteLine($"Счет 1: {account1.Balance}");
            Console.WriteLine($"Счет 2: {account2.Balance}");
        }
    }
}
