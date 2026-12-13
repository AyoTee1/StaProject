using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace StaProject.StepDefinitions;

[Binding]
public sealed class CommonSteps(ScenarioContext context)
{
    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int expected)
    {
        var response = context.Get<RestResponse>( ContextKeys.LastResponse);

        Assert.That((int)response.StatusCode, Is.EqualTo(expected),
            $"Expected HTTP {expected}, but received " +
            $"{(int)response.StatusCode}. " +
            $"Response body: {response.Content}");
    }
}