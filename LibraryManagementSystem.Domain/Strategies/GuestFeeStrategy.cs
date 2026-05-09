using LibraryManagementSystem.Domain.Interfaces;

namespace LibraryManagementSystem.Domain.Strategies;

public class GuestFeeStrategy : ILateFeeStrategy
{
    public decimal CalculateFee(int days)
    {
        return days * 1.00m;
    }
}
