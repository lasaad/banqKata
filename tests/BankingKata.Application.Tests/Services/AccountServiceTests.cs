using BankingKata.Application.Services;
using BankingKata.Domain;
using BankingKata.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BankingKata.Application.Tests.Services;

public class AccountServiceTests
{
    [Fact]
    // Vérifie l’affichage des transactions avec date, montant et solde, du plus récent au plus ancien.
    public void PrintStatement_WithTransactions_ShouldPrintFormattedStatement()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        account.Deposit(1000m, new DateTime(2026, 1, 10));
        account.Deposit(2000m, new DateTime(2026, 1, 13));
        account.Withdraw(500m, new DateTime(2026, 1, 14));
        repository.Save(account);
        using var output = new StringWriter();
        var service = new AccountService(repository, output);

        service.PrintStatement(account.Id);

        output.ToString().Should().Be(string.Join(Environment.NewLine,
            "DATE | AMOUNT | BALANCE",
            "14/01/2026 | -500 | 2500",
            "13/01/2026 | 2000 | 3000",
            "10/01/2026 | 1000 | 1000",
            string.Empty));
    }

    [Fact]
    // Vérifie qu’un compte sans transaction affiche uniquement l’en-tête du relevé.
    public void PrintStatement_WithoutTransactions_ShouldPrintHeaderOnly()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        repository.Save(account);
        using var output = new StringWriter();
        var service = new AccountService(repository, output);

        service.PrintStatement(account.Id);

        output.ToString().Should().Be($"DATE | AMOUNT | BALANCE{Environment.NewLine}");
    }
    // Vérifie que le service effectue le retrait et enregistre le nouveau solde.
    [Fact]
    public void Withdraw_Should_Update_Account_Balance_And_Record_Transaction()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        account.Deposit(1000m, new DateTime(2026, 1, 10));
        repository.Save(account);
        var service = new AccountService(repository);

        service.Withdraw(account.Id, 400m, new DateTime(2026, 1, 13));

        account.Balance.Should().Be(600m);
        account.Transactions.Should().HaveCount(2);
        account.Transactions[1].Amount.Should().Be(-400m);
    }

    // Vérifie que le service refuse un dépôt négatif et laisse le compte inchangé.
    [Fact]
    public void Deposit_Negative_Amount_Should_Be_Rejected_By_Service()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        repository.Save(account);
        var service = new AccountService(repository);

        var action = () => service.Deposit(account.Id, -100m, new DateTime(2026, 1, 10));

        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("amount");
        account.Balance.Should().Be(0m);
        account.Transactions.Should().BeEmpty();
    }

    // Vérifie que le service refuse un retrait négatif et laisse le compte inchangé.
    [Fact]
    public void Withdraw_Negative_Amount_Should_Be_Rejected_By_Service()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        account.Deposit(1000m, new DateTime(2026, 1, 10));
        repository.Save(account);
        var service = new AccountService(repository);

        var action = () => service.Withdraw(account.Id, -100m, new DateTime(2026, 1, 13));

        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("amount");
        account.Balance.Should().Be(1000m);
        account.Transactions.Should().HaveCount(1);
    }
}
