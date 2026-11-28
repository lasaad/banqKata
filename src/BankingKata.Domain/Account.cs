using BankingKata.Domain.Exceptions;

namespace BankingKata.Domain;

public class Account
{
    private readonly List<Transaction> _transactions = [];

    public Guid Id { get; } = Guid.NewGuid();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();
    public decimal Balance => _transactions.Sum(t => t.Amount);

    /// <summary>
    /// M�thode de d�pot
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="date"></param>
    public void Deposit(decimal amount, DateTime date)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        _transactions.Add(new Transaction(date, amount));
    }

    public void Withdraw(decimal amount, DateTime date)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        if (amount > Balance)
        {
            throw new InsufficientFundsException("Cannot withdraw more than available balance");
        }

        _transactions.Add(new Transaction(date, -amount));
    }

    /// <summary>
    /// M�thode de r�cup�ration du relev�
    /// </summary>
    /// <returns></returns>
    public IReadOnlyList<StatementLine> GetStatement()
    {
        var lines = new List<StatementLine>();
        decimal runningBalance = 0m;

        foreach (var transaction in _transactions.OrderBy(t => t.Date))
        {
            runningBalance += transaction.Amount;
            lines.Add(new StatementLine(transaction.Date, transaction.Amount, runningBalance));
        }

        return lines
            .OrderByDescending(line => line.Date)
            .ToList()
            .AsReadOnly();
    }
}
