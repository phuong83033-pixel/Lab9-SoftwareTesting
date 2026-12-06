using BankAccountApp;
using Xunit;

namespace BankAccountTests
{
    public class BankAccountTests
    {
        // Debit: EP (valid partition) + BVA (amount 0, amount == balance)
        [Theory]
        [InlineData("John Doe", 1000, 200, 800)]    // EP: normal debit
        [InlineData("Jane Smith", 500, 100, 400)]
        [InlineData("Alice Johnson", 300, 50, 250)]
        [InlineData("Boundary Zero", 100, 0, 100)]  // BVA: lower boundary
        [InlineData("Boundary Full", 100, 100, 0)]  // BVA: amount == balance
        public void Debit_ValidAmount_UpdatesBalance(string name, decimal initial, decimal debit, decimal expected)
        {
            var account = new BankAccount(name, initial);
            account.Debit(debit);
            Assert.Equal(expected, account.Balance);
        }

        // Debit: EP (invalid partition) + BVA (just above balance)
        [Theory]
        [InlineData("Bob Brown", 100, 150)]           // EP: amount > balance
        [InlineData("Just Over", 100, 100.01)]        // BVA: balance + 0.01
        public void Debit_InsufficientFunds_ThrowsException(string name, decimal initial, decimal debit)
        {
            var account = new BankAccount(name, initial);
            Assert.Throws<InvalidOperationException>(() => account.Debit(debit));
            Assert.Equal(initial, account.Balance);   // balance unchanged
        }

        [Theory]
        [InlineData("John Doe", 1000, 200, 1200)]
        [InlineData("Jane Smith", 500, 100, 600)]
        [InlineData("Alice Johnson", 300, 50, 350)]
        [InlineData("Boundary Zero", 100, 0, 100)]    // BVA: credit 0
        public void Credit_ValidAmount_UpdatesBalance(string name, decimal initial, decimal credit, decimal expected)
        {
            var account = new BankAccount(name, initial);
            account.Credit(credit);
            Assert.Equal(expected, account.Balance);
        }

        [Theory]
        [InlineData("John Doe", 1000, 200, 800)]
        [InlineData("Jane Smith", 500, 100, 400)]
        [InlineData("Alice Johnson", 300, 50, 250)]
        [InlineData("Boundary Full", 100, 100, 0)]
        public void Withdraw_ValidAmount_UpdatesBalance(string name, decimal initial, decimal withdraw, decimal expected)
        {
            var account = new BankAccount(name, initial);
            account.Withdraw(withdraw);
            Assert.Equal(expected, account.Balance);
        }

        [Fact]
        public void Withdraw_InsufficientFunds_ThrowsException()
        {
            var account = new BankAccount("Bob Brown", 100);
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(150));
        }
    }
}
