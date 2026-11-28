namespace BankingKata.Application.Ports;

using BankingKata.Domain;

//Interface pour la persistance
public interface IAccountRepository
{
    Account? GetById(Guid id);
    void Save(Account account);
}
