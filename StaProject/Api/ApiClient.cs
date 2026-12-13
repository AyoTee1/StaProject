using System.Text.Json;
using System.Text.Json.Serialization;
using StaProject.Utilities;
using Reqnroll;
using RestSharp;

namespace StaProject.Api;

/// <summary>
/// One instance per scenario.
/// Owns the RestClient, attaches the bearer token when available,
/// and records the latest HTTP response.
/// </summary>
public sealed class ApiClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };


    private readonly RestClient _client;
    private readonly ScenarioContext _context;

    public ApiClient(ScenarioContext context)
    {
        _context = context;

        var settings = TestSettings.Current;

        _client = new RestClient(
            new RestClientOptions(settings.BaseUrl)
            {
                Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds)
            });
    }

    /// <summary>
    /// Sends an HTTP request and stores the response
    /// in the scenario context.
    /// </summary>

    public async Task<RestResponse> SendAsync(
        string resource,
        Method method,
        object? body = null,
        IDictionary<string, string>? query = null)
    {
        var request = new RestRequest(resource, method);

        // Add query parameters to the request.
        if (query is not null)
        {
            foreach (var parameter in query)
            {
                request.AddQueryParameter(parameter.Key, parameter.Value);
            }
        }

        // Add JSON body when provided.
        if (body is not null)
            request.AddStringBody(JsonSerializer.Serialize(body, JsonOptions), ContentType.Json);

        // Attach the bearer token when one exists.
        if (_context.TryGetValue(ContextKeys.AccessToken, out string? token)
            && !string.IsNullOrWhiteSpace(token))
        {
            request.AddHeader("Authorization", $"Bearer {token}");
        }

        var response = await _client.ExecuteAsync(request);

        // Store the latest response for CommonSteps.
        _context[ContextKeys.LastResponse] = response;

        return response;
    }


    /// <summary>
    /// Deserialises the HTTP response into the requested model.
    /// </summary>
    public static T Parse<T>(RestResponse response)
    {
        if (string.IsNullOrWhiteSpace(response.Content))
        {
            throw new InvalidOperationException(
                $"Cannot parse empty body as {typeof(T).Name} " +
                $"(HTTP {(int)response.StatusCode}).");
        }

        return JsonSerializer.Deserialize<T>(
                   response.Content,
                   JsonOptions)
               ?? throw new InvalidOperationException(
                   $"Body deserialised to null for {typeof(T).Name}.");
    }
    
    /// <summary>
    /// Ensures the API operation completed successfully.
    /// </summary>
    public static void EnsureSuccessful(RestResponse response, string operation)
    {
        if (!response.IsSuccessful)
        {
            throw new InvalidOperationException(
                $"{operation} failed. " +
                $"HTTP {(int)response.StatusCode}. " +
                $"Response: {response.Content}");
        }
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
