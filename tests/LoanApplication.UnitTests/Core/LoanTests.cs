using LoanApplication.Core.Common;
using LoanApplication.Core.LoanAggregate;

namespace LoanApplication.UnitTests.Core;

// Tên test theo mẫu: Method_Condition_ExpectedResult, đọc lên là hiểu test kiểm tra gì.
public class LoanTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 9, 0, 0, TimeSpan.FromHours(7));

    // Helper tạo hồ sơ hợp lệ; test nào cần sai chỗ nào thì chỉ đổi đúng tham số đó.
    private static Loan ValidLoan(
        string name = "Tran Van A",
        string nationalId = "079201001234",
        decimal income = 20_000_000m,
        decimal amount = 100_000_000m,
        int term = 24)
        => Loan.Submit(name, nationalId, income, amount, term, Now);

    [Fact]
    public void Submit_WithValidData_CreatesSubmittedLoan()
    {
        var loan = ValidLoan();

        Assert.Equal(LoanStatus.Submitted, loan.Status);
        Assert.Equal(100_000_000m, loan.Amount);
        Assert.Equal(Now, loan.SubmittedAt);
        Assert.NotEqual(Guid.Empty, loan.Id);
    }

    // [Theory] + [InlineData]: chạy cùng một test với nhiều bộ dữ liệu.
    [Theory]
    [InlineData(4_999_999)]   // dưới mức tối thiểu 1 đồng
    [InlineData(500_000_001)] // trên mức tối đa 1 đồng
    public void Submit_WithAmountOutOfRange_Throws(decimal amount)
    {
        Assert.Throws<DomainException>(() => ValidLoan(amount: amount));
    }

    [Theory]
    [InlineData(5_000_000)]   // đúng biên dưới vẫn hợp lệ
    [InlineData(500_000_000)] // đúng biên trên vẫn hợp lệ
    public void Submit_WithAmountOnBoundary_Succeeds(decimal amount)
    {
        var loan = ValidLoan(income: 25_000_000m, amount: amount);

        Assert.Equal(amount, loan.Amount);
    }

    [Fact]
    public void Submit_WithAmountAboveTwentyTimesMonthlyIncome_Throws()
    {
        Assert.Throws<DomainException>(() => ValidLoan(income: 20_000_000m, amount: 400_000_001m));
    }

    [Fact]
    public void Submit_WithAmountEqualToTwentyTimesMonthlyIncome_Succeeds()
    {
        var loan = ValidLoan(income: 20_000_000m, amount: 400_000_000m);

        Assert.Equal(400_000_000m, loan.Amount);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(61)]
    public void Submit_WithTermOutOfRange_Throws(int term)
    {
        Assert.Throws<DomainException>(() => ValidLoan(term: term));
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]        // thiếu số
    [InlineData("07920100123A")] // có chữ
    public void Submit_WithInvalidNationalId_Throws(string nationalId)
    {
        Assert.Throws<DomainException>(() => ValidLoan(nationalId: nationalId));
    }

    [Fact]
    public void Approve_WhenSubmitted_SetsApproved()
    {
        var loan = ValidLoan();

        loan.Approve();

        Assert.Equal(LoanStatus.Approved, loan.Status);
    }

    [Fact]
    public void Approve_WhenAlreadyRejected_Throws()
    {
        var loan = ValidLoan();
        loan.Reject("Low credit score");

        Assert.Throws<DomainException>(() => loan.Approve());
    }

    [Fact]
    public void Reject_WithoutReason_Throws()
    {
        var loan = ValidLoan();

        Assert.Throws<DomainException>(() => loan.Reject("  "));
    }
}
