
using BackendTask.Services.Contracts;
using Newtonsoft.Json;

namespace BackendTask.Services;

public class JsonService : IJsonService
{
    public TModel ParseJsonTo<TModel>(string json)
    {
        ArgumentException.ThrowIfNullOrEmpty(json);

        var deserialized = JsonConvert.DeserializeObject<TModel>(json);

        return deserialized;
    }
}
