using LibraryManagementSystem.Domain.Interfaces;

namespace LibraryManagementSystem.Domain.Strategies;

public class StudentFeeStrategy : ILateFeeStrategy
{
    public decimal CalculateFee(int days)
    {
        return days * 2.00m;
    }
}
