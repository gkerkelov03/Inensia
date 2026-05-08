
namespace BackendTask.Services.Contracts;

public interface IJsonService : IService
{
    TModel ParseJsonTo<TModel>(string json);
}