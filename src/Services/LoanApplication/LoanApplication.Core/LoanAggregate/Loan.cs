using LoanApplication.Core.Common;

namespace LoanApplication.Core.LoanAggregate;

/// <summary>
/// Hồ sơ vay. Đây là "entity" trung tâm của service: mọi luật nghiệp vụ về hồ sơ vay nằm ở đây,
/// không nằm rải rác trong controller hay service.
/// </summary>
public sealed class Loan
{
    // Các hằng số nghiệp vụ (đơn vị: VND, tháng)
    public const decimal MinAmount = 5_000_000m;
    public const decimal MaxAmount = 500_000_000m;
    public const int MinTermMonths = 6;
    public const int MaxTermMonths = 60;

    // "private set": bên ngoài chỉ đọc được, muốn đổi phải đi qua method có kiểm tra luật.
    public Guid Id { get; private set; }
    public string ApplicantName { get; private set; } = default!;
    public string NationalId { get; private set; } = default!;
    public decimal MonthlyIncome { get; private set; }
    public decimal Amount { get; private set; }
    public int TermMonths { get; private set; }
    public LoanStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTimeOffset SubmittedAt { get; private set; }

    // Constructor private không tham số: chỉ để EF Core dùng khi đọc từ DB (Phase 2, bước Infrastructure).
    private Loan() { }

    /// <summary>
    /// Cách DUY NHẤT để tạo hồ sơ vay mới. Không qua được kiểm tra thì không có object,
    /// nên trong hệ thống không bao giờ tồn tại một hồ sơ vay sai luật.
    /// </summary>
    public static Loan Submit(
        string applicantName,
        string nationalId,
        decimal monthlyIncome,
        decimal amount,
        int termMonths,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(applicantName))
            throw new DomainException("Applicant name is required.");

        if (string.IsNullOrWhiteSpace(nationalId) || nationalId.Length != 12 || !nationalId.All(char.IsDigit))
            throw new DomainException("National ID must be exactly 12 digits.");

        if (monthlyIncome <= 0)
            throw new DomainException("Monthly income must be greater than zero.");

        if (amount is < MinAmount or > MaxAmount)
            throw new DomainException($"Amount must be between {MinAmount:N0} and {MaxAmount:N0} VND.");

        if (amount > monthlyIncome * 20)
            throw new DomainException("Amount must not exceed 20 times monthly income.");

        if (termMonths is < MinTermMonths or > MaxTermMonths)
            throw new DomainException($"Term must be between {MinTermMonths} and {MaxTermMonths} months.");

        return new Loan
        {
            Id = Guid.CreateVersion7(), // Guid v7 có thứ tự theo thời gian → index trong SQL Server không bị phân mảnh
            ApplicantName = applicantName.Trim(),
            NationalId = nationalId,
            MonthlyIncome = monthlyIncome,
            Amount = amount,
            TermMonths = termMonths,
            Status = LoanStatus.Submitted,
            SubmittedAt = now,
        };
    }

    /// <summary>Duyệt hồ sơ. Chỉ duyệt được khi đang ở trạng thái Submitted.</summary>
    public void Approve()
    {
        EnsureStatus(LoanStatus.Submitted);
        Status = LoanStatus.Approved;
    }

    /// <summary>Từ chối hồ sơ, bắt buộc phải có lý do.</summary>
    public void Reject(string reason)
    {
        EnsureStatus(LoanStatus.Submitted);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Rejection reason is required.");

        Status = LoanStatus.Rejected;
        RejectionReason = reason.Trim();
    }

    private void EnsureStatus(LoanStatus expected)
    {
        if (Status != expected)
            throw new DomainException($"Loan must be {expected} but is {Status}.");
    }
}
