namespace LibraryManagementSystem.Domain.Interfaces;

public interface ILateFeeStrategy
{
    decimal CalculateFee(int days);
}
