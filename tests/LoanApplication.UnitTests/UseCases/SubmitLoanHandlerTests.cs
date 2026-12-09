using LoanApplication.Core.LoanAggregate;
using LoanApplication.UseCases.Loans;

namespace LoanApplication.UnitTests.UseCases;

public class SubmitLoanHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 9, 0, 0, TimeSpan.FromHours(7));

    [Fact]
    public void Handle_WithValidCommand_CreatesSubmittedLoanFromCommand()
    {
        var command = new SubmitLoanCommand(
            "  Tran Van A  ",
            "079201001234",
            20_000_000m,
            100_000_000m,
            24);

        var loan = new SubmitLoanHandler().Handle(command, Now);

        Assert.Equal("Tran Van A", loan.ApplicantName);
        Assert.Equal(command.NationalId, loan.NationalId);
        Assert.Equal(command.MonthlyIncome, loan.MonthlyIncome);
        Assert.Equal(command.Amount, loan.Amount);
        Assert.Equal(command.TermMonths, loan.TermMonths);
        Assert.Equal(LoanStatus.Submitted, loan.Status);
        Assert.Equal(Now, loan.SubmittedAt);
    }
}
