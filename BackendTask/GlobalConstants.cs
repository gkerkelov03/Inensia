namespace BackendTask;

public static class GlobalConstants
{
    public static string AppDirectory
    {
        get
        {
            var binPath = Environment.CurrentDirectory;

            var partToRemove = Path.Combine(
                Path.DirectorySeparatorChar + "bin",
                "Debug",
                "net8.0"
            );

            var appDirectory = binPath.Replace(
               partToRemove,
               string.Empty
            );

            return appDirectory;
        }
    }
}