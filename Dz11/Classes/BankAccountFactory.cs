using System.Collections;
namespace Dz11tum
{
    public class BankAccountFactory
    {
        private Hashtable AccountsTable=new Hashtable();
        public uint CreateAccount()
        {
           BankAccount NewAccount= new BankAccount();
            AccountsTable.Add(NewAccount.accountNumber, NewAccount);
            return NewAccount.accountNumber;
        }

        public uint CreateAccount(AccountType accountType)
        {
            BankAccount NewAccount= new BankAccount(accountType);
            AccountsTable.Add(NewAccount.accountNumber, NewAccount);
            return NewAccount.accountNumber;
        }

        public uint CreateAccount(decimal initialBalance, AccountType accountType)
        {
            BankAccount NewAccount = new BankAccount(initialBalance, accountType);
            AccountsTable.Add(NewAccount.accountNumber, NewAccount);
            return NewAccount.accountNumber;
        }

        public uint CreateAccount(decimal initialBalance)
        {
            BankAccount NewAccount = new BankAccount(initialBalance);
            AccountsTable.Add(NewAccount.accountNumber, NewAccount);
            return NewAccount.accountNumber;
        
        }
        public void Delete(uint accountNumber)
        {
            AccountsTable.Remove(accountNumber);
        }
    }
}
