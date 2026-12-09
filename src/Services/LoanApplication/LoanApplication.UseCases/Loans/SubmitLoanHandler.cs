using LoanApplication.Core.LoanAggregate;

namespace LoanApplication.UseCases.Loans;

/// <summary>Coordinates submitting a loan application through the domain model.</summary>
public sealed class SubmitLoanHandler
{
    public Loan Handle(SubmitLoanCommand command, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(command);

        return Loan.Submit(
            command.ApplicantName,
            command.NationalId,
            command.MonthlyIncome,
            command.Amount,
            command.TermMonths,
            now);
    }
}
