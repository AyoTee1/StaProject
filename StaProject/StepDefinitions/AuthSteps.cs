using StaProject.Models;
using StaProject.Services;
using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;

namespace StaProject.StepDefinitions;

[Binding]
public sealed class AuthSteps(ScenarioContext context, AuthApi auth)
{
    [When("I log in with username {string} and password {string}")]
    public async Task WhenILogInWithUsernameStringAndPasswordString(string username, string password)
    {
        await auth.LoginAsync(username, password);
    }

    [Given("I am authenticated as {string} with password {string}")]
    public async Task GivenIAmAuthenticatedAsStringWithPasswordString(string username, string password)
    {
        var response = await auth.LoginAsync(username, password);

        Assert.That(response.AccessToken, Is.Not.Null, $"Authentication failed: {response.AccessToken} is missing.");

        Assert.That( context.ContainsKey(ContextKeys.AccessToken), Is.True, "Login did not yield an access token.");
    }

    [Then("an access token should be stored in the scenario context")]
    public void ThenAnAccessTokenShouldBeStoredInTheScenarioContext()
    {
        Assert.That( context.ContainsKey(ContextKeys.AccessToken), Is.True, "Access token was not stored.");

        var token = context.Get<string>(ContextKeys.AccessToken);

        Assert.That(token, Is.Not.Null.And.Not.Empty);

        var login = context.Get<LoginResponse>( ContextKeys.LoginResponse);

        Assert.That(token, Is.EqualTo(login.AccessToken));
    }

    [When("I request the current authenticated user")]
    public async Task WhenIRequestTheCurrentAuthenticatedUser()
    {
        await auth.GetCurrentUserAsync();
    }

    [Then("the current user id should be {int}")]
    public void ThenTheCurrentUserIdShouldBeInt(int id)
    {
        var user = context.Get<User>( ContextKeys.CurrentUser);

        Assert.That(user.Id, Is.EqualTo(id));
    }

    [Then("the current user first name should be {string}")]
    public void ThenTheCurrentUserFirstNameShouldBeString(string firstName)
    {
        var user = context.Get<User>( ContextKeys.CurrentUser);

        Assert.That(user.FirstName, Is.EqualTo(firstName));
    }

    [Then("the current user last name should be {string}")]
    public void ThenTheCurrentUserLastNameShouldBeString(string lastName)
    {
        var user = context.Get<User>( ContextKeys.CurrentUser);

        Assert.That(user.LastName, Is.EqualTo(lastName));
    }
}
