using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34
{
    public abstract class BankAccount
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }
        public string Owner { get; }
        public BankAccount(string accountNumber, string owner, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма должна быть положительной");
            Balance += amount;
            Console.WriteLine($"На счет {AccountNumber} внесено {amount:C}. Новый баланс: {Balance:C}");
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма должна быть положительной");
            if (amount > Balance)
            {
                Console.WriteLine($"Недостаточно средств на счете {AccountNumber}. Требуется: {amount:C}, доступно: {Balance:C}");
                return false;
            }
            Balance -= amount;
            Console.WriteLine($"Со счета {AccountNumber} снято {amount:C}. Новый баланс: {Balance:C}");
            return true;
        }

        public virtual void PrintStatement()
        {
            Console.WriteLine($"Счет: {AccountNumber}, Владелец: {Owner}, Баланс: {Balance:C}");
        }
    }

    public class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; }

        public CheckingAccount(string accountNumber, string owner, decimal overdraftLimit, decimal initialBalance = 0)
            : base(accountNumber, owner, initialBalance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма должна быть положительной");
            if (amount > Balance + OverdraftLimit)
            {
                Console.WriteLine($"Превышен лимит овердрафта на счете {AccountNumber}. Максимум можно снять: {Balance + OverdraftLimit:C}");
                return false;
            }
            Balance -= amount;
            Console.WriteLine($"Со счета {AccountNumber} снято {amount:C}. Новый баланс: {Balance:C} (овердрафт использован: {(Balance < 0 ? -Balance : 0):C})");
            return true;
        }

        public override void PrintStatement()
        {
            base.PrintStatement();
            Console.WriteLine($"  Тип: Текущий, Лимит овердрафта: {OverdraftLimit:C}");
        }
    }

    public class SavingsAccount : BankAccount
    {
        public double InterestRate { get; }

        public SavingsAccount(string accountNumber, string owner, double interestRate, decimal initialBalance = 0)
            : base(accountNumber, owner, initialBalance)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            decimal interest = Balance * (decimal)(InterestRate / 100);
            Deposit(interest);
            Console.WriteLine($"На счет {AccountNumber} начислены проценты: {interest:C} по ставке {InterestRate}%");
        }

        public override void PrintStatement()
        {
            base.PrintStatement();
            Console.WriteLine($" Тип: Сберегательный, Процентная ставка: {InterestRate}%");
        }
    }

    public class CreditAccount : BankAccount
    {
        public decimal CreditLimit { get; }
        public DateTime DueDate { get; }

        public CreditAccount(string accountNumber, string owner, decimal creditLimit, DateTime dueDate)
            : base(accountNumber, owner, creditLimit)
        {
            CreditLimit = creditLimit;
            DueDate = dueDate;
        }

        public override void Deposit(decimal amount)
        {
            base.Deposit(amount);
            Console.WriteLine($" Задолженность уменьшена. Остаток кредита: {CreditLimit - Balance:C}");
        }

        public override bool Withdraw(decimal amount)
        {
            Console.WriteLine($"Снятие с кредитного счета {AccountNumber} невозможно. Используйте дебетовые карты или наличные.");
            return false;
        }

        public void CheckDueDate()
        {
            if (DateTime.Now > DueDate)
                Console.WriteLine($"ВНИМАНИЕ! По кредитному счету {AccountNumber} просрочка платежа!");
            else
                Console.WriteLine($"До срока погашения по счету {AccountNumber} осталось: {(DueDate - DateTime.Now).Days} дней.");
        }

        public override void PrintStatement()
        {
            Console.WriteLine($"Кредитный счет: {AccountNumber}, Владелец: {Owner}");
            Console.WriteLine($"  Задолженность: {Balance:C}, Кредитный лимит: {CreditLimit:C}, Срок погашения: {DueDate:dd.MM.yyyy}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Система банковских счетов \n");

            BankAccount checkAcc = new CheckingAccount("CHK-001", "Иван Иванов", 50000, 10000);
            BankAccount savAcc = new SavingsAccount("SAV-001", "Петр Петров", 5.0, 50000);
            BankAccount credAcc = new CreditAccount("CRD-001", "Сидор Сидоров", 100000, new DateTime(2025, 12, 31));

            BankAccount[] accounts = { checkAcc, savAcc, credAcc };

            checkAcc.Withdraw(12000);
            checkAcc.Withdraw(50000);
            checkAcc.PrintStatement();
            Console.WriteLine();

            savAcc.Deposit(5000);
            ((SavingsAccount)savAcc).ApplyInterest();
            savAcc.PrintStatement();
            Console.WriteLine();

            credAcc.Deposit(20000);
            ((CreditAccount)credAcc).CheckDueDate();
            credAcc.PrintStatement();
        }
    }
}

