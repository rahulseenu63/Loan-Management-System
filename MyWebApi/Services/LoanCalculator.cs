namespace MyWebApi.Services;

public abstract class Loan
{
    public double LoanAmount { get; set; }
    public int TenureYears { get; set; }
    public double InterestRate { get; protected set; }

    protected Loan(double amount, int tenure)
    {
        if (amount <= 0)
            throw new ArgumentException("Invalid loan amount");

        LoanAmount = amount;
        TenureYears = tenure;
    }

    public abstract void CalculateInterest();

    public double CalculateEMI()
    {
        double monthlyRate = InterestRate / (12 * 100);
        int months = TenureYears * 12;

        return (LoanAmount * monthlyRate * Math.Pow(1 + monthlyRate, months)) /
               (Math.Pow(1 + monthlyRate, months) - 1);
    }
}
public class HomeLoan : Loan
{
    public HomeLoan(double amount, int tenure) : base(amount, tenure) { }

    public override void CalculateInterest()
    {
        InterestRate = 8.5;
    }
}

public class PersonalLoan : Loan
{
    public PersonalLoan(double amount, int tenure) : base(amount, tenure) { }

    public override void CalculateInterest()
    {
        InterestRate = 12.5;
    }
}

public class VehicleLoan : Loan
{
    public VehicleLoan(double amount, int tenure) : base(amount, tenure) { }

    public override void CalculateInterest()
    {
        InterestRate = 9.5;
    }
}