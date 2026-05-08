
using BackendTask.Enums;
using BackendTask.Models;
using BackendTask.Services.Contracts;

namespace BackendTask.Services;

public class ApplicationService(IMovieStarsService movieStarsService, INetSalaryService netSalaryService)
    : IApplicationService
{
    public void Run()
    {
        var userChoice = ReadUserChoiceFromTheConsole();

        while (userChoice is not UserChoice.Exit)
        {
            if (userChoice is UserChoice.ShowMovieStarsList)
            {
                IEnumerable<MovieStar> movieStars;

                try
                {
                    movieStars = movieStarsService.GetMovieStarsList();
                }
                catch
                {
                    Console.WriteLine("A fatal error occured, please check the logs for more details!");
                    return;
                }

                var currentYear = DateTime.Now.Year;

                foreach (var movieStar in movieStars)
                {
                    Console.WriteLine($"{movieStar.Name} {movieStar.Surname}");
                    Console.WriteLine(movieStar.Sex);
                    Console.WriteLine(movieStar.Nationality);
                    Console.WriteLine($"{currentYear - movieStar.DateOfBirth.Year} years old");
                    Console.WriteLine();
                }
            }
            else if (userChoice is UserChoice.CalculateNetSalary)
            {
                var grossSalary = ReadGrossSalaryFromTheConsole();
                var allTaxes = netSalaryService.GetAllTaxes(grossSalary);
                var netSalary = netSalaryService.CalculateNetSalary(grossSalary);

                foreach (var keyValuePair in allTaxes)
                {
                    var (taxName, taxMoney) = keyValuePair;

                    Console.WriteLine($"{taxName}: {taxMoney}");
                }

                Console.WriteLine($"Your net salary is: {netSalary}");
            }

            userChoice = ReadUserChoiceFromTheConsole();
        }
    }

    private UserChoice ReadUserChoiceFromTheConsole()
    {
        DisplayMainMenu();

        Console.Write("Enter a command number (1, 2 or 3): ");
        var commandAsString = Console.ReadLine();

        var isParsedCorrectly = int.TryParse(commandAsString, out int userChoice);

        while (!isParsedCorrectly || userChoice < 1 || userChoice > 3)
        {
            PrintSeparationLine();
            Console.WriteLine("You entered invalid command number. Try again please.");
            Console.Write("Enter a command number (1, 2 or 3): ");

            commandAsString = Console.ReadLine();
            isParsedCorrectly = int.TryParse(commandAsString, out userChoice);
        }
        PrintSeparationLine();

        var userChoiceEnum = (UserChoice)Enum.Parse(typeof(UserChoice), commandAsString);

        return userChoiceEnum;
    }

    private double ReadGrossSalaryFromTheConsole()
    {
        Console.Write("Enter your gross salary: ");
        var grossSalaryAsString = Console.ReadLine();

        var isParsedCorrectly = double.TryParse(grossSalaryAsString, out double grossSalary);

        while (!isParsedCorrectly || grossSalary < 0)
        {
            PrintSeparationLine();
            Console.WriteLine("You entered invalid salary. Try again please.");
            Console.Write("Enter your gross salary: ");

            isParsedCorrectly = double.TryParse(Console.ReadLine(), out grossSalary);
        }

        PrintSeparationLine();
        return grossSalary;
    }

    private void DisplayMainMenu()
    {
        PrintSeparationLine();
        Console.WriteLine("Main Manu");
        PrintSeparationLine();

        Console.WriteLine("1. View Movie Stars List");
        Console.WriteLine("2. Calculate Net Salary ");
        Console.WriteLine("3. Exit");
        PrintSeparationLine();
    }

    private void PrintSeparationLine()
        => Console.WriteLine(new string('-', 9));
}
