using StaProject.Api;
using StaProject.Services;
using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;
using RestSharp;
using AventStack.ExtentReports.Gherkin;
using AventStack.ExtentReports.Gherkin.Model;

namespace StaProject.Hooks;

[Binding]
public sealed class Hooks(      
    IObjectContainer container,
    ScenarioContext context)
{
    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        ExtentReportManager.InitReport();
    }

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext)
    {
        ExtentReportManager.Feature =
            ExtentReportManager.GetReporter()
                .CreateTest<Feature>(featureContext.FeatureInfo.Title);
    }

    [BeforeScenario]
    public void RegisterDependencies()
    {
        // Register the shared HTTP client.
        container.RegisterTypeAs<ApiClient, ApiClient>();

        // Register API services.
        container.RegisterTypeAs<AuthApi, AuthApi>();
        container.RegisterTypeAs<UsersApi, UsersApi>();
        container.RegisterTypeAs<ProductsApi, ProductsApi>();
        container.RegisterTypeAs<CartsApi, CartsApi>();

        // Create the ExtentReports scenario node.
        ExtentReportManager.Scenario =
            ExtentReportManager.Feature?
                .CreateNode<Scenario>(context.ScenarioInfo.Title);
    }

    [AfterStep]
    public void AfterStep()
    {
        var stepType =
            context.StepContext.StepInfo.StepDefinitionType.ToString();

        var stepText = context.StepContext.StepInfo.Text;

        var keyword = new GherkinKeyword(stepType);

        var node = ExtentReportManager.Scenario?
            .CreateNode(keyword, stepText);

        if (node is null)
            return;

        if (context.TestError is null)
        {
            node.Pass("Step passed");
        }
        else
        {
            node.Fail(context.TestError.Message);
        }
    }

    [AfterScenario]
    public void DumpLastResponseOnFailure()
    {
        if (context.TestError is null)
            return;

        if (!context.TryGetValue(
                ContextKeys.LastResponse,
                out RestResponse? response)
            || response is null)
            return;

        TestContext.Out.WriteLine(
            $"[Scenario] {context.ScenarioInfo.Title}");

        TestContext.Out.WriteLine(
            $"[Last response] {(int)response.StatusCode} {response.ResponseUri}");

        TestContext.Out.WriteLine(
            $"[Response body] {response.Content}");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        ExtentReportManager.FlushReport();
    }
}
