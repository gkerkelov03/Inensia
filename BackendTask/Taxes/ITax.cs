namespace BackendTask.Taxes;

public interface ITax
{
    //returns the amount that need to be taxed based on a certain grossSalary
    //not the amount after taxation
    double CalculateForGrossSalary(double grossSalary);

    string Name { get; }
}