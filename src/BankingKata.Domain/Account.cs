namespace BankingKata.Domain;

public class Account
{
    private readonly List<Transaction> _transactions = [];

    public Guid Id { get; } = Guid.NewGuid();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();
    public decimal Balance => _transactions.Sum(t => t.Amount);

    public void Deposit(decimal amount, DateTime date)
    {
        _transactions.Add(new Transaction(date, amount));
    }

    public void Withdraw(decimal amount, DateTime date)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException("Cannot withdraw more than available balance");
        }

        _transactions.Add(new Transaction(date, -amount));
    }

    public IReadOnlyList<StatementLine> GetStatement()
    {
        var lines = new List<StatementLine>();
        decimal runningBalance = 0m;

        foreach (var transaction in _transactions)
        {
            runningBalance += transaction.Amount;
            lines.Add(new StatementLine(transaction.Date, transaction.Amount, runningBalance));
        }

        return lines
            .OrderByDescending(l => l.Date)
            .ToList()
            .AsReadOnly();
    }
}
