using System.Reflection;
using Autofac;
using BackendTask.Taxes;
using Serilog;
using BackendTask.Services.Contracts;
using static BackendTask.GlobalConstants;

//The Logs are stored in the logs folder at the root of the project
//If it doesn't exist it will be automatically created
ConfigureLogger();

var container = ConfigureContainer();
var application = container.Resolve<IApplicationService>();

application.Run();

IContainer ConfigureContainer()
{
    var builder = new ContainerBuilder();
    var thisAssembly = Assembly.GetExecutingAssembly();

    //we register all the classes that implement the IService interface
    //so ApplicationService is registered as IApplicationService an so on..
    builder
        .RegisterAssemblyTypes(thisAssembly)
        .Where(type => typeof(IService).IsAssignableFrom(type) && type.IsClass)
        .AsImplementedInterfaces();


    //Here we register all the classes that implement the ITax interface as ITax.
    //This allows us to inject IEnumerable<ITax> and get all of them.
    //If you want to add a new tax just go in the folder Taxes and create
    //a new class that implements the interface ITax. The new tax will be applied automatically.
    builder
        .RegisterAssemblyTypes(thisAssembly)
        .Where(type => typeof(ITax).IsAssignableFrom(type) && type.IsClass)
        .As<ITax>();

    var container = builder.Build();

    return container;
}

void ConfigureLogger()
{
    var logFilesPath = Path.Combine(AppDirectory, "Logs", "log-.txt");

    Log.Logger = new LoggerConfiguration()
        .WriteTo
        .File(logFilesPath, rollingInterval: RollingInterval.Day)
        .CreateLogger();
}