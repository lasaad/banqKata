namespace BankingKata.Domain;

public record StatementLine(DateTime Date, decimal Amount, decimal Balance);
