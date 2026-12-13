using StaProject.Api;
using StaProject.Models;
using StaProject.Utilities;
using Reqnroll;
using RestSharp;

namespace StaProject.Services;

public class UsersApi(
    ApiClient client,
    ScenarioContext context) : ApiService(client)
{
    /// <summary>
    /// GET /users?limit=0 returns the complete user dataset.
    /// </summary>
    public async Task<UsersResponse> GetAllUsersAsync()
    {
        var response = await Client.SendAsync(
            "users",
            Method.Get,
            query: new Dictionary<string, string>
            {
                ["limit"] = "0"
            });

        EnsureSuccessful(response, "Get all users");

        var result = ApiClient.Parse<UsersResponse>(response);

        context[ContextKeys.AllUsers] = result;

        return result;
    }

    /// <summary>
    /// GET /users/filter?key=...&value=...
    /// </summary>
    public async Task<UsersResponse> FilterAsync(string key, string value)
    {
        var response = await Client.SendAsync(
            "users/filter",
            Method.Get,
            query: new Dictionary<string, string>
            {
                ["key"] = key,
                ["value"] = value,
                ["limit"] = "0"
            });

        EnsureSuccessful(response, "Filter users");

        var result = ApiClient.Parse<UsersResponse>(response);
        context[ContextKeys.FilteredUsers] = result;

        return result;
    }

    /// <summary>
    /// POST /users/add
    /// DummyJSON simulates user creation.
    /// </summary>
    public async Task<User> AddUserAsync(User user)
    {
        var response = await Client.SendAsync(
            "users/add",
            Method.Post,
            user);

        EnsureSuccessful(response, "Add user");

        var created = ApiClient.Parse<User>(response);

        context[ContextKeys.CreatedUser] = created;

        return created;
    }
}