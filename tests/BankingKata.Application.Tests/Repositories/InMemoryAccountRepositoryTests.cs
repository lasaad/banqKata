using BankingKata.Application.Ports;
using BankingKata.Domain;
using BankingKata.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BankingKata.Application.Tests.Repositories;

public class InMemoryAccountRepositoryTests
{
    // Vérifie qu’un compte sauvegardé peut être retrouvé avec son identifiant.
    [Fact]
    public void Save_And_GetById_Should_Persist_And_Retrieve_Account()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();
        var depositDate = new DateTime(2026, 1, 10);

        account.Deposit(1000m, depositDate);
        repository.Save(account);

        var retrievedAccount = repository.GetById(account.Id);

        retrievedAccount.Should().NotBeNull();
        retrievedAccount!.Id.Should().Be(account.Id);
        retrievedAccount.Balance.Should().Be(1000m);
        retrievedAccount.Transactions.Should().HaveCount(1);
    }

    // Vérifie qu’un identifiant inconnu ne retourne aucun compte.
    [Fact]
    public void GetById_With_Unknown_Id_Should_Return_Null()
    {
        var repository = new InMemoryAccountRepository();
        var unknownId = Guid.NewGuid();

        var result = repository.GetById(unknownId);

        result.Should().BeNull();
    }

    // Vérifie que le dépôt conserve plusieurs comptes.
    [Fact]
    public void Save_Multiple_Accounts_Should_Store_All()
    {
        var repository = new InMemoryAccountRepository();
        var account1 = new Account();
        var account2 = new Account();

        account1.Deposit(1000m, new DateTime(2026, 1, 10));
        account2.Deposit(2000m, new DateTime(2026, 1, 10));

        repository.Save(account1);
        repository.Save(account2);

        var retrieved1 = repository.GetById(account1.Id);
        var retrieved2 = repository.GetById(account2.Id);

        retrieved1.Should().NotBeNull();
        retrieved2.Should().NotBeNull();
        retrieved1!.Balance.Should().Be(1000m);
        retrieved2!.Balance.Should().Be(2000m);
    }

    // Vérifie qu’une nouvelle sauvegarde met à jour le compte existant.
    [Fact]
    public void Save_Same_Account_Twice_Should_Update()
    {
        var repository = new InMemoryAccountRepository();
        var account = new Account();

        account.Deposit(1000m, new DateTime(2026, 1, 10));
        repository.Save(account);

        account.Deposit(500m, new DateTime(2026, 1, 13));
        repository.Save(account);

        var retrieved = repository.GetById(account.Id);

        retrieved.Should().NotBeNull();
        retrieved!.Balance.Should().Be(1500m);
        retrieved.Transactions.Should().HaveCount(2);
    }
}
