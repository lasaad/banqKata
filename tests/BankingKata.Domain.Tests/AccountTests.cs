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

    [Fact]
    public void GetStatement_On_Empty_Account_Should_Return_Empty_List()
    {
        var account = new Account();

        var statement = account.GetStatement();

        statement.Should().BeEmpty();
    }

    [Fact]
    public void GetStatement_With_One_Deposit_Should_Return_One_Line()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);

        account.Deposit(1000m, depositDate);

        var statement = account.GetStatement();

        statement.Should().HaveCount(1);
        var line = statement[0];
        line.Date.Should().Be(depositDate);
        line.Amount.Should().Be(1000m);
        line.Balance.Should().Be(1000m);
    }

    [Fact]
    public void GetStatement_With_One_Withdrawal_Should_Return_Line_With_Negative_Amount()
    {
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);
        var withdrawDate = new DateTime(2026, 1, 13);

        account.Deposit(1000m, depositDate);
        account.Withdraw(500m, withdrawDate);

        var statement = account.GetStatement();

        statement.Should().HaveCount(2);
        var withdrawalLine = statement[0];
        withdrawalLine.Date.Should().Be(withdrawDate);
        withdrawalLine.Amount.Should().Be(-500m);
        withdrawalLine.Balance.Should().Be(500m);
    }

    [Fact]
    public void GetStatement_With_Multiple_Transactions_Should_Calculate_Running_Balance()
    {
        var account = new Account();
        var date1 = new DateTime(2026, 1, 10);
        var date2 = new DateTime(2026, 1, 13);
        var date3 = new DateTime(2026, 1, 14);

        account.Deposit(1000m, date1);
        account.Deposit(2000m, date2);
        account.Withdraw(500m, date3);

        var statement = account.GetStatement();

        statement.Should().HaveCount(3);
        statement[0].Balance.Should().Be(2500m);
        statement[1].Balance.Should().Be(3000m);
        statement[2].Balance.Should().Be(1000m);
    }

    [Fact]
    public void GetStatement_Should_Return_Lines_In_Reverse_Chronological_Order()
    {
        var account = new Account();
        var date1 = new DateTime(2026, 1, 10);
        var date2 = new DateTime(2026, 1, 13);
        var date3 = new DateTime(2026, 1, 14);

        account.Deposit(1000m, date1);
        account.Deposit(2000m, date2);
        account.Withdraw(500m, date3);

        var statement = account.GetStatement();

        statement.Should().HaveCount(3);
        statement[0].Date.Should().Be(date3);
        statement[1].Date.Should().Be(date2);
        statement[2].Date.Should().Be(date1);
    }

    [Fact]
    public void GetStatement_Acceptance_Test_With_Example_From_Specification()
    {
        var account = new Account();
        var date10Jan = new DateTime(2026, 1, 10);
        var date13Jan = new DateTime(2026, 1, 13);
        var date14Jan = new DateTime(2026, 1, 14);

        account.Deposit(1000m, date10Jan);
        account.Deposit(2000m, date13Jan);
        account.Withdraw(500m, date14Jan);

        var statement = account.GetStatement();

        statement.Should().HaveCount(3);

        // Most recent first
        statement[0].Date.Should().Be(date14Jan);
        statement[0].Amount.Should().Be(-500m);
        statement[0].Balance.Should().Be(2500m);

        statement[1].Date.Should().Be(date13Jan);
        statement[1].Amount.Should().Be(2000m);
        statement[1].Balance.Should().Be(3000m);

        statement[2].Date.Should().Be(date10Jan);
        statement[2].Amount.Should().Be(1000m);
        statement[2].Balance.Should().Be(1000m);
    }


    [Fact]
    public void GetStatement_Should_Calculate_Balances_In_Chronological_Order_When_Transactions_Are_Recorded_Out_Of_Order()
    {
        var account = new Account();
        var date10Jan = new DateTime(2026, 1, 10);
        var date13Jan = new DateTime(2026, 1, 13);
        var date14Jan = new DateTime(2026, 1, 14);

        account.Deposit(2000m, date13Jan);
        account.Withdraw(500m, date14Jan);
        account.Deposit(1000m, date10Jan);

        var statement = account.GetStatement();

        statement.Should().HaveCount(3);
        statement[0].Date.Should().Be(date14Jan);
        statement[0].Amount.Should().Be(-500m);
        statement[0].Balance.Should().Be(2500m);
        statement[1].Date.Should().Be(date13Jan);
        statement[1].Amount.Should().Be(2000m);
        statement[1].Balance.Should().Be(3000m);
        statement[2].Date.Should().Be(date10Jan);
        statement[2].Amount.Should().Be(1000m);
        statement[2].Balance.Should().Be(1000m);
    }
}
