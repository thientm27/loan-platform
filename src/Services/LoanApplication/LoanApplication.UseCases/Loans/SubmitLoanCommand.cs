namespace LoanApplication.UseCases.Loans;

/// <summary>Data needed to submit a loan application.</summary>
public sealed record SubmitLoanCommand(
    string ApplicantName,
    string NationalId,
    decimal MonthlyIncome,
    decimal Amount,
    int TermMonths);
