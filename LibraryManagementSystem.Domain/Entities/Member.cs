using LibraryManagementSystem.Domain.Interfaces;

namespace LibraryManagementSystem.Domain.Entities;

/// <summary>
/// Abstract base class for library members.
/// Encapsulates the late fee strategy and delegates calculation.
/// </summary>
public abstract class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    private ILateFeeStrategy _feeStrategy;

    protected Member(ILateFeeStrategy feeStrategy)
    {
        _feeStrategy = feeStrategy;
    }

    public void SetFeeStrategy(ILateFeeStrategy feeStrategy)
    {
        _feeStrategy = feeStrategy;
    }

    public decimal CalculateFee(int days)
    {
        return _feeStrategy.CalculateFee(days);
    }
}
