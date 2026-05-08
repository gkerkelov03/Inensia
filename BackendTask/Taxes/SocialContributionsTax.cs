
namespace BackendTask.Taxes;

public class SocialContributionsTax : ITax
{
    public string Name => "Social Contributions Tax";

    public double CalculateForGrossSalary(double grossSalary)
    {
        const int taxationThreshold = 1000;
        const int socialContributionThreshold = 3000;
        const double socialContributionTaxRate = 0.15;

        var isTaxationNeeded = grossSalary > taxationThreshold;

        if (!isTaxationNeeded)
        {
            return 0;
        }

        if (grossSalary > socialContributionThreshold)
        {
            grossSalary = socialContributionThreshold;
        }

        var taxableMoney = grossSalary - taxationThreshold;
        var tax = taxableMoney * socialContributionTaxRate;

        return tax;
    }
}