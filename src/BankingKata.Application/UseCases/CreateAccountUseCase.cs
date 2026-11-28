namespace BankingKata.Application.UseCases;

using BankingKata.Application.Ports;
using BankingKata.Domain;

public class CreateAccountUseCase
{
    private readonly IAccountRepository _repository;

    public CreateAccountUseCase(IAccountRepository repository)
    {
        _repository = repository;
    }

    public Guid Execute()
    {
        var account = new Account();
        _repository.Save(account);
        return account.Id;
    }
}
