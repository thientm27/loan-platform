namespace LoanApplication.Core.LoanAggregate;

/// <summary>Trạng thái của một hồ sơ vay.</summary>
public enum LoanStatus
{
    Submitted = 1, // Đã nộp, chờ chấm điểm
    Approved = 2,  // Đã duyệt
    Rejected = 3,  // Bị từ chối
}
