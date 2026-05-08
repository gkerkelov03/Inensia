
using BackendTask.Models;

namespace BackendTask.Services.Contracts;

public interface IMovieStarsService : IService
{
    IEnumerable<MovieStar> GetMovieStarsList();
}