using RestSharp;

namespace StaProject.Api;

public abstract class ApiService(ApiClient client)
{
    protected ApiClient Client { get; } = client;

    /// <summary>
    /// Validates whether an API request completed successfully.
    /// </summary>
    protected static void EnsureSuccessful(
        RestResponse response,
        string operation)
    {
        if (!response.IsSuccessful)
        {
            throw new InvalidOperationException(
                $"{operation} failed. " +
                $"HTTP {(int)response.StatusCode} " +
                $"{response.StatusDescription}. " +
                $"Response: {response.Content}");
        }
    }
}