using System;

namespace BankAccount_TutorialMicrosoft
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("Marco", 1000);
            Console.WriteLine($"Account {account.Number} was created for {account.Owner} with {account.Saldo} balance.");

            account.MakePrelievo(500, DateTime.Now, "Rent payment");
            Console.WriteLine(account.Saldo);
            account.MakeDeposito(100, DateTime.Now, "friend paid me back");
            Console.WriteLine(account.Saldo);

            Console.WriteLine(account.GetStoricoConto());

            // Test that the initial balances must be positive:
            try
            {
                BankAccount invalidAccount = new BankAccount("invalid", -55);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine("Exception caught creating account with negative balance");
                Console.WriteLine(e.ToString());
            }

            // Test for a negative balance
            try
            {
                account.MakePrelievo(750, DateTime.Now, "Attempt to overdraw");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine("Exception caught trying to overdraw");
                Console.WriteLine(e.ToString());
            }
        }
    }
}
