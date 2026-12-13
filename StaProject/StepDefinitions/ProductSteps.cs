using StaProject.Models;
using StaProject.Services;
using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;

namespace StaProject.StepDefinitions;

[Binding]
public class ProductSteps(ScenarioContext context, ProductsApi productsApi)
{
    [When("I search for products matching {string}")]
    public async Task WhenISearchForProductsMatchingString(string term) => await productsApi.SearchAsync(term);

    [Then("the product {string} should have a price of {double}")]
    public void ThenTheProductStringShouldHaveAPriceOfDouble(string title, double price)
    {
        var result = context.Get<ProductsResponse>(ContextKeys.ProductsResult);
        var product = result.Products.SingleOrDefault(p => p.Title == title);
        Assert.That(product, Is.Not.Null, $"No product titled '{title}' in the search results.");
        Assert.That(product!.Price, Is.EqualTo(price).Within(0.001));
    }

    [When("I retrieve product number {int} using pagination selecting {string}")]
    public async Task WhenIRetrieveProductNumberIntUsingPaginationSelectingString(int position, string select) =>
        // 15th product => limit 1, skip 14
        await productsApi.GetPageAsync(limit: 1, skip: position - 1, select: select);

    [Then("the response should contain only {int} product")]
    public void ThenTheResponseShouldContainOnlyIntProduct(int count)
    {
        var result = context.Get<ProductsResponse>(ContextKeys.ProductsResult);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Products, Has.Count.EqualTo(count));
            Assert.That(result.Limit, Is.EqualTo(count));
        }
    }

    [Then("the paginated product should have id {int}, title {string} and price {double}")]
    public void ThenThePaginatedProductShouldHaveIdIntTitleStringAndPriceDouble(int id, string title, double price)
    {
        var product = context.Get<ProductsResponse>(ContextKeys.ProductsResult).Products.Single();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(product.Id, Is.EqualTo(id));
            Assert.That(product.Title, Is.EqualTo(title));
            Assert.That(product.Price, Is.EqualTo(price).Within(0.001));
        }
    }

    [When("I update the title of product {int} to {string}")]
    public async Task WhenIUpdateTheTitleOfProductIntToString(int id, string title) => await productsApi.UpdateTitleAsync(id, title);

    [Then("the updated product {int} should have the title {string}")]
    public void ThenTheUpdatedProductIntShouldHaveTheTitleString(int id, string title)
    {
        var product = context.Get<Product>(ContextKeys.UpdatedProduct);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(product.Id, Is.EqualTo(id));
            Assert.That(product.Title, Is.EqualTo(title));
        }
    }
}
