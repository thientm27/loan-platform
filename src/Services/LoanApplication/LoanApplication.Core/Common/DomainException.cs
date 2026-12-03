namespace LoanApplication.Core.Common;

/// <summary>
/// Lỗi vi phạm luật nghiệp vụ (business rule).
/// Tách riêng khỏi Exception thông thường để tầng Web biết mà trả HTTP 400 (lỗi do người dùng),
/// thay vì 500 (lỗi hệ thống).
/// </summary>
public sealed class DomainException(string message) : Exception(message);
