namespace BankingKata.Application.Services;

using System.Globalization;
using BankingKata.Application.Exceptions;
using BankingKata.Application.Ports;
using BankingKata.Application.Services.Interface;
using BankingKata.Domain;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;
    private readonly TextWriter _output;

    public AccountService(IAccountRepository repository, TextWriter? output = null)
    {
        _repository = repository;
        _output = output ?? Console.Out;
    }

    /// <summary>
    /// Cr�e un compte
    /// </summary>
    /// <returns></returns>
    public Guid CreateAccount()
    {
        var account = new Account();
        _repository.Save(account);
        return account.Id;
    }

    /// <summary>
    /// D�poser des fonds
    /// </summary>
    /// <param name="accountId"></param>
    /// <param name="amount"></param>
    /// <param name="date"></param>
    /// <exception cref="AccountNotFoundException"></exception>
    public void Deposit(Guid accountId, decimal amount, DateTime date)
    {
        var account = _repository.GetById(accountId);
        if (account == null)
        {
            throw new AccountNotFoundException(accountId);
        }

        account.Deposit(amount, date);
        _repository.Save(account);
    }

    /// <summary>
    /// Afficher le relev�
    /// </summary>
    /// <param name="accountId"></param>
    /// <exception cref="AccountNotFoundException"></exception>
    public void Withdraw(Guid accountId, decimal amount, DateTime date)
    {
        var account = _repository.GetById(accountId);
        if (account == null)
        {
            throw new AccountNotFoundException(accountId);
        }

        account.Withdraw(amount, date);
        _repository.Save(account);
    }
    public void PrintStatement(Guid accountId)
    {
        var account = _repository.GetById(accountId);
        if (account == null)
        {
            throw new AccountNotFoundException(accountId);
        }

        _output.WriteLine("DATE | AMOUNT | BALANCE");

        foreach (var line in account.GetStatement())
        {
            _output.WriteLine(
                $"{line.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)} | " +
                $"{line.Amount.ToString(CultureInfo.InvariantCulture)} | " +
                $"{line.Balance.ToString(CultureInfo.InvariantCulture)}");
        }
    }
}
