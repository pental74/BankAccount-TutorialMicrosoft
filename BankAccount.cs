using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount_TutorialMicrosoft
{
    struct Transazione
    {
        public decimal Amount;
        public DateTime Date;
        public string Notes;
    }
    class BankAccount
    {
        //  Attributi
        // Statico = il valore di partenza è 1234567890 e dopo ciascuna istanziazione aumenterà di 1 (vd costruttore)
        private static int s_numeroContoBase = 1234567890;
        private List<Transazione> _allTransactions = new List<Transazione>();


        // Proprietà - il programmatore ha deciso che non fossero anche attributi
        public string Number { get; }
        public string Owner { get; set; }
        public decimal Saldo
        {
            get
            {
                decimal balance = 0;
                foreach (var item in _allTransactions)
                {
                    balance += item.Amount;
                }

                return balance;
            }
        }

        // Costruttore
        #region Constructor
        public BankAccount(string name, decimal initialBalance)
        {
            Number = s_numeroContoBase.ToString();
            s_numeroContoBase++;

            Owner = name;
            MakeDeposito(initialBalance, DateTime.Now, "Initial balance");
        }
        #endregion




        #region DepositAndWithdrawal
        public void MakeDeposito(decimal amount, DateTime date, string note)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount of deposit must be positive");
            }

            Transazione deposito;
            deposito.Amount = amount;
            deposito.Date = date;
            deposito.Notes= note;

            _allTransactions.Add(deposito);
        }

        public void MakePrelievo(decimal amount, DateTime date, string note)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount of withdrawal must be positive");
            }
            if (Saldo - amount < 0)
            {
                throw new InvalidOperationException("Not sufficient funds for this withdrawal");
            }
            Transazione prelievo;
            prelievo.Amount = amount;
            prelievo.Date = date;
            prelievo.Notes = note;
            
            _allTransactions.Add(prelievo);
        }
        #endregion

        #region History
        public string GetStoricoConto()
        {
            var report = new System.Text.StringBuilder();

            decimal balance = 0;
            report.AppendLine("Date\t\tAmount\tBalance\tNote");
            foreach (var item in _allTransactions)
            {
                balance += item.Amount;
                report.AppendLine($"{item.Date.ToShortDateString()}\t{item.Amount}\t{balance}\t{item.Notes}");
            }

            return report.ToString();
        }
        #endregion
    }
}
