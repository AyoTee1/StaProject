using Microsoft.Extensions.Configuration;

namespace StaProject.Utilities;

public sealed class TestSettings
{
    private static readonly Lazy<TestSettings> Instance = new(Load);

    public static TestSettings Current => Instance.Value;

    public string BaseUrl { get; set; } = "https://dummyjson.com/";

    public int TimeoutSeconds { get; set; } = 30;

    public CredentialSettings Credentials { get; set; } = new();

    private static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables(prefix: "API_")
            .Build();

        return config.Get<TestSettings>()
               ?? throw new InvalidOperationException(
                   "Unable to bind appsettings.json to TestSettings.");
    }
}

public sealed class CredentialSettings
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}