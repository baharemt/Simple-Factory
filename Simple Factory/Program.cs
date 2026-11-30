string environment = "Production";

var storage = StorageFactory.Create(environment);

storage.Save("report.txt", "Report content");

public interface IStorage
{
    void Save(string fileName, string content);
}

public class LocalStorage : IStorage
{
    private readonly string _directory;

    public LocalStorage(string directory)
    {
        _directory = directory;
    }

    public void Save(string fileName, string content)
    {
        Console.WriteLine(
            $"Saving {fileName} to {_directory}");
    }
}

public class CloudStorage : IStorage
{
    private readonly string _bucketName;

    public CloudStorage(string bucketName)
    {
        _bucketName = bucketName;
    }

    public void Save(string fileName, string content)
    {
        Console.WriteLine(
            $"Uploading {fileName} to {_bucketName}");
    }
}

public static class StorageFactory
{
    public static IStorage Create(string environment)
    {
        return environment.ToLowerInvariant() switch
        {
            "development" => new LocalStorage("./files"),

            "production" => new CloudStorage("reports-bucket"),

            _ => throw new NotSupportedException(
                $"Unsupported environment: {environment}")
        };
    }
}