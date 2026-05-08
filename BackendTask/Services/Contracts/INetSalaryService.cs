
namespace BackendTask.Services.Contracts;

public interface INetSalaryService : IService
{
    //Income tax -> xxx
    //Some other tax -> xxx
    IDictionary<string, double> GetAllTaxes(double grossSalary);

    double CalculateNetSalary(double grossSalary);
}