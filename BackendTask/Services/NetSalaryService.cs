
using BackendTask.Services.Contracts;
using BackendTask.Taxes;

namespace BackendTask.Services;

public class NetSalaryService(IEnumerable<ITax> taxes) : INetSalaryService
{
    public double CalculateNetSalary(double grossSalary)
    {
        var netSalary = grossSalary;

        foreach (var tax in taxes)
        {
            var taxMoney = tax.CalculateForGrossSalary(grossSalary);
            netSalary -= taxMoney;
        }

        return netSalary;
    }

    public IDictionary<string, double> GetAllTaxes(double grossSalary)
    {
        var allTaxes = new Dictionary<string, double>();

        foreach (var tax in taxes)
        {
            var taxMoney = tax.CalculateForGrossSalary(grossSalary);
            allTaxes.Add(tax.Name, taxMoney);
        }

        return allTaxes;
    }
}
