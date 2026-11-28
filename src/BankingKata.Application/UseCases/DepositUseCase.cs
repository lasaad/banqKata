namespace BankingKata.Application.UseCases;

using BankingKata.Application.Exceptions;
using BankingKata.Application.Ports;

public class DepositUseCase
{
    private readonly IAccountRepository _repository;

    public DepositUseCase(IAccountRepository repository)
    {
        _repository = repository;
    }

    public void Execute(Guid accountId, decimal amount, DateTime date)
    {
        var account = _repository.GetById(accountId);
        if (account == null)
        {
            throw new AccountNotFoundException(accountId);
        }

        account.Deposit(amount, date);
        _repository.Save(account);
    }
}
