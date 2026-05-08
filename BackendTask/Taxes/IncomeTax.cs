namespace BackendTask.Taxes;

public class IncomeTax : ITax
{
    public string Name => "Income Tax";

    public double CalculateForGrossSalary(double grossSalary)
    {
        const int taxationTreshold = 1000;
        const double taxRate = 0.1;

        var isTaxationNeeded = grossSalary > taxationTreshold;

        if (!isTaxationNeeded)
        {
            return 0;
        }

        var taxableMoney = grossSalary - taxationTreshold;
        var tax = taxableMoney * taxRate;

        return tax;
    }
}