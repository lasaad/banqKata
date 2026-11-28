namespace BankingKata.Application.Services.Interface;

public interface IAccountService
{
    Guid CreateAccount();
    void Deposit(Guid accountId, decimal amount, DateTime date);
    void Withdraw(Guid accountId, decimal amount, DateTime date);
    void PrintStatement(Guid accountId);
}
