
using BackendTask.Models;
using BackendTask.Services.Contracts;
using Newtonsoft.Json;
using Serilog;
using static BackendTask.GlobalConstants;

namespace BackendTask.Services;

public class MovieStarsService(IJsonService jsonParser) : IMovieStarsService
{
    private static string InputFilePath =
        Path.Combine(AppDirectory, "input.txt");

    public IEnumerable<MovieStar> GetMovieStarsList()
    {
        string json;
        try
        {
            json = File.ReadAllText(InputFilePath);
        }
        catch (FileNotFoundException e)
        {
            Log.Error("The input file for the show movie stars feature was not found. {ErrorMessage}", e.Message);
            throw;
        }
        catch (IOException e)
        {
            Log.Error("Cannot read the input file for the show movie stars feature. {ErrorMessage}", e.Message);
            throw;
        }

        IEnumerable<MovieStar> movieStars;
        try
        {
            movieStars = jsonParser.ParseJsonTo<IEnumerable<MovieStar>>(json);
        }
        catch (JsonSerializationException)
        {
            Log.Error("Json serialization exception, cannot deserialize this data into this object");
            throw;
        }
        catch (ArgumentException)
        {
            Log.Error("Your json is either null or empty");
            throw;
        }

        return movieStars;
    }
}
