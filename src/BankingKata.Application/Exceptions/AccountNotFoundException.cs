namespace BankingKata.Application.Exceptions;

public class AccountNotFoundException : Exception
{
    //Exception levée lorsqu'un compte n'est pas trouvé
    public AccountNotFoundException(Guid accountId)
        : base($"Account with id '{accountId}' not found")
    {
    }
}
