namespace BankingKata.Application.Ports;

using BankingKata.Domain;

public interface IAccountRepository
{
    Account? GetById(Guid id);
    void Save(Account account);
}
