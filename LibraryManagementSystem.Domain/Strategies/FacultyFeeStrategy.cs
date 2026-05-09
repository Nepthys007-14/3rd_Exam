using LibraryManagementSystem.Domain.Interfaces;

namespace LibraryManagementSystem.Domain.Strategies;

public class FacultyFeeStrategy : ILateFeeStrategy
{
    public decimal CalculateFee(int days)
    {
        return days * 0.50m;
    }
}
