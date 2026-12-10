using Dz11tum;

namespace BankAccountTest
{
    [TestClass]
    public sealed class BankAccountTest
    {
        [TestMethod]
        public void Withdraw_PositiveAmount()
        {
            var BankAccount = new BankAccount(1000m);


            BankAccount.Withdraw(400m);


            Assert.AreEqual(600m, BankAccount.Balance);
        }

        [TestMethod]
        public void Withdraw_NegativeAmount_Unchanged()
        {

            BankAccount BankAccount = new BankAccount(1000m);

            var result = BankAccount.Withdraw(-10m);

            Assert.IsFalse(result);
            Assert.AreEqual(1000m, BankAccount.Balance);
        }

        [TestMethod]
        public void Withdraw_MoreThanBalance_Unchanged()
        {
            var BankAccount = new BankAccount(500m);

            var result = BankAccount.Withdraw(1000m);

            Assert.IsFalse(result);
            Assert.AreEqual(500m, BankAccount.Balance);
        }

        [TestMethod]
        public void Deposit_ValidAmount_Increases()
        {
            var BankAccount = new BankAccount(1000m);

            BankAccount.Deposit(500);

            Assert.AreEqual(1500m, BankAccount.Balance);
        }

        [TestMethod]
        public void Deposit_NegativeAmount_Unchanged()
        {
            var BankAccount = new BankAccount(1000m);

            var result = BankAccount.Deposit(-10);

            Assert.IsFalse(result);
            Assert.AreEqual(1000m, BankAccount.Balance);
        }

        [TestMethod]
        public void DepositFromOther_GoodCase_ChangesAmountOfMoney()
        {
            var BankAccount1 = new BankAccount(1000m);
            var BankAccount2 = new BankAccount(500m);

            BankAccount1.DepositFromOther(ref BankAccount2, 250m);

            Assert.AreEqual(1250m, BankAccount1.Balance);
            Assert.AreEqual(250m, BankAccount2.Balance);
        }

        [TestMethod]
        public void DepositFromOther_NegativeAmountOfTransaction_Unchanged()
        {
            var BankAccount1 = new BankAccount(1000m);
            var BankAccount2 = new BankAccount(500m);

            var result =BankAccount1.DepositFromOther(ref BankAccount2, -250m);

            Assert.IsFalse(result);
            Assert.AreEqual(1000m, BankAccount1.Balance);
            Assert.AreEqual(500m, BankAccount2.Balance);
        }

        [TestMethod]
        public void DepositFromOther_MoreThanOnAccount_Unchanged()
        {
            var Bankaccount1 = new BankAccount(1500m);
            var Bankaccount2 = new BankAccount(1000m);

            var result = Bankaccount1.DepositFromOther(ref Bankaccount2, 1500m);

            Assert.IsFalse(result);
            Assert.AreEqual(1500m,Bankaccount1.Balance);
            Assert.AreEqual(1000m,Bankaccount2.Balance);
        }

        [TestMethod]
        public void Dispose_CreatesTransactionFileWithHistory()
        {
            foreach (var oldFile in Directory.GetFiles(".", "Account_*_Transactions.txt"))
            {
                File.Delete(oldFile);
            }

            var account = new BankAccount(1000m);
            account.Deposit(500m);
            account.Withdraw(200m);

            account.Dispose();

            var createdFiles = Directory.GetFiles(".", "Account_*_Transactions.txt");
            Assert.AreEqual(1, createdFiles.Length, "Файл выписки не был создан.");

            string fileContent = File.ReadAllText(createdFiles[0]);
            StringAssert.Contains(fileContent, "Выписка по счету");
            StringAssert.Contains(fileContent, "Пополнение");
            StringAssert.Contains(fileContent, "Снятие");
            StringAssert.Contains(fileContent, "Итоговый баланс: 1300");

            File.Delete(createdFiles[0]);
        }
    }
    }

