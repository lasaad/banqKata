namespace BankingKata.Infrastructure.Persistence;

using BankingKata.Application.Ports;
using BankingKata.Domain;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<Guid, Account> _accounts = [];

    public Account? GetById(Guid id)
    {
        _accounts.TryGetValue(id, out var account);
        return account;
    }

    public void Save(Account account)
    {
        _accounts[account.Id] = account;
    }
}
