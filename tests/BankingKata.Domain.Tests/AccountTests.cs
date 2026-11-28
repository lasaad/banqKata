using BankingKata.Domain;
using FluentAssertions;
using Xunit;

namespace BankingKata.Domain.Tests;

public class AccountTests
{
    [Fact]
    public void NewAccount_Should_Have_Zero_Balance()
    {
        var account = new Account();

        account.Balance.Should().Be(0m);
    }

    [Fact]
    public void Deposit_Should_Increase_Balance()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var depositAmount = 1000m;

        account.Deposit(depositAmount, depositDate);

        account.Balance.Should().Be(1000m);
    }

    [Fact]
    public void Multiple_Deposits_Should_Add_Up()
    {
        var account = new Account();
        var date1 = new DateTime(2026, 1, 10);
        var date2 = new DateTime(2026, 1, 13);

        account.Deposit(1000m, date1);
        account.Deposit(2000m, date2);

        account.Balance.Should().Be(3000m);
    }

    [Fact]
    public void Deposit_Should_Record_Transaction_With_Date_And_Positive_Amount()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var depositAmount = 1000m;

        account.Deposit(depositAmount, depositDate);

        account.Transactions.Should().HaveCount(1);
        var transaction = account.Transactions[0];
        transaction.Date.Should().Be(depositDate);
        transaction.Amount.Should().Be(depositAmount);
    }

    [Fact]
    public void Withdraw_Should_Decrease_Balance()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var withdrawDate = new DateTime(2026, 1, 13);

        account.Deposit(1000m, depositDate);
        account.Withdraw(500m, withdrawDate);

        account.Balance.Should().Be(500m);
    }

    [Fact]
    public void Withdraw_Should_Record_Transaction_With_Negative_Amount()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var withdrawDate = new DateTime(2026, 1, 13);

        account.Deposit(1000m, depositDate);
        account.Withdraw(500m, withdrawDate);

        account.Transactions.Should().HaveCount(2);
        var withdrawTransaction = account.Transactions[1];
        withdrawTransaction.Date.Should().Be(withdrawDate);
        withdrawTransaction.Amount.Should().Be(-500m);
    }

    [Fact]
    public void Withdraw_Equal_To_Balance_Should_Be_Allowed()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var withdrawDate = new DateTime(2026, 1, 13);

        account.Deposit(1000m, depositDate);
        account.Withdraw(1000m, withdrawDate);

        account.Balance.Should().Be(0m);
    }

    [Fact]
    public void Withdraw_Greater_Than_Balance_Should_Throw_And_Not_Modify_Account()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var withdrawDate = new DateTime(2026, 1, 13);

        account.Deposit(1000m, depositDate);

        var action = () => account.Withdraw(1500m, withdrawDate);

        action.Should().Throw<InsufficientFundsException>()
            .WithMessage("*Cannot withdraw more than available balance*");

        account.Balance.Should().Be(1000m);
        account.Transactions.Should().HaveCount(1);
    }
}
