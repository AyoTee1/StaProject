using StaProject.Api;
using StaProject.Models;
using StaProject.Utilities;
using Reqnroll;
using RestSharp;

namespace StaProject  .Services;

public class AuthApi(ApiClient client, ScenarioContext context) : ApiService(client)
{
    public async Task<LoginResponse> LoginAsync(
        string username,
        string password)
    {
        var credentials = new
        {
            username,
            password
        };

        var response = await Client.SendAsync(
            "auth/login",
            Method.Post,
            credentials);

        EnsureSuccessful(response, "Login");

        var result = ApiClient.Parse<LoginResponse>(response);

        context[ContextKeys.LoginResponse] = result;
        context[ContextKeys.AccessToken] = result.AccessToken;

        return result;
    }

    public async Task<User> GetCurrentUserAsync()
    {
        var response = await Client.SendAsync(
            "auth/me",
            Method.Get);

        EnsureSuccessful(response, "Get current user");

        var user = ApiClient.Parse<User>(response);

        context[ContextKeys.CurrentUser] = user;

        return user;
    }
}