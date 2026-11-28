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
}
