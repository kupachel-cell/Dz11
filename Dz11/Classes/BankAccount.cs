using System.Collections;
using System.Diagnostics;
namespace Dz11tum
{
    public class BankAccount : IDisposable
    {
        private static uint _accountCounter { get; set; }
       public uint _accountNumber { get; private set;  }
        private decimal balance { get; set; }
        private AccountType type { get; set; }
        private Queue _transactions = new Queue();
        private bool _disposed = false;

        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= _transactions.Count)
                {
                    throw new IndexOutOfRangeException("Транзакция с таким индексом не найдена.");
                }
                object[] array = _transactions.ToArray();
                return (BankTransaction)array[index];
            }
        }
       public BankAccount() 
        {
            balance = 0m;
            type = AccountType.Current;
            _accountNumber = GenerateAccountNumber();
        }

        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
            type = AccountType.Current;
            _accountNumber = GenerateAccountNumber();
        }

        public BankAccount(AccountType accountType) 
        {
            balance = 0m;
            type = accountType;
            _accountNumber = GenerateAccountNumber();
        }
        public BankAccount(decimal initialBalance, AccountType accountType)
        {
            balance = initialBalance;
            type = accountType;
            _accountNumber = GenerateAccountNumber();
        }
        private static uint GenerateAccountNumber()
        {
            return _accountCounter++;
        }

        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null|| right is null) return false;
            return left.accountNumber== right.accountNumber;
        }
        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }

        public override bool Equals(object? obj)
        {
            if (obj is BankAccount other)
            {
                return this.accountNumber == other.accountNumber;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return accountNumber.GetHashCode();
        }
        public uint accountNumber
        {
            get { return _accountNumber + 1; }
        }

        public decimal Balance
        {
            get { return balance; }
        }

        public AccountType Type
        {
            get { return type; }
        }

        public bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                BankTransaction transaction = new BankTransaction(amount);
                _transactions.Enqueue(transaction);
                return true;
            }
            else
            {
                Console.WriteLine("Сумма пополнения должна быть больше нуля.");
                return false;
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && balance >= amount)
            {
                balance -= amount;
                BankTransaction transaction = new BankTransaction(-amount);
                _transactions.Enqueue(transaction);
                return true;
            }
            else
            {
                Console.WriteLine("Ошибка: Недостаточно средств на счете.");
                return false;
            }
        }

        public bool DepositFromOther(ref BankAccount sourceAccount, decimal amount)
        {
            if (sourceAccount is null || ReferenceEquals(sourceAccount,this))
            {
                Console.WriteLine("Такого счета нет");
                return false;
            }
            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть больше нуля.");
                return false;
            }

            if (sourceAccount.Withdraw(amount))
            {

                Deposit(amount);
                Console.WriteLine($"Успешно переведено {amount} со счета №{sourceAccount.accountNumber} на счет №{this.accountNumber}.");
                return true;
            }

            return false;
        }
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"Информация о счете\nНомер счета: {_accountNumber}\nТип счета:   {Type}\nБаланс:      {Balance:C}");
        }
    
        public void Dispose()
        {
            if (!_disposed)
            {
                string fileName = $"Account_{accountNumber}_Transactions.txt";

                using (StreamWriter writer = new StreamWriter(fileName, true))
                {
                    writer.WriteLine($"Выписка по счету №{accountNumber} (Тип: {Type})");
                    while (_transactions.Count > 0)
                    {
                        BankTransaction trans = (BankTransaction)_transactions.Dequeue();
                        string operation = trans.Amount >= 0 ? "Пополнение" : "Снятие";
                        writer.WriteLine($"Дата: {trans.TransactionDate} | {operation}: {trans.Amount} руб.");
                    }
                    writer.WriteLine($"Итоговый баланс: {Balance} руб.\n");
                }

                _disposed = true;
                GC.SuppressFinalize(this);

       
           
                }
            }

        }
    }
    
