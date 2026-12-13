using System.Globalization;
using StaProject.Models;
using StaProject.Services;
using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;

namespace StaProject  .StepDefinitions;

[Binding]
public class CartSteps(ScenarioContext context, CartsApi cartsApi)
{
    [When("I add the following products to a cart for user {int}")]
    public async Task WhenIAddTheFollowingProductsToACartForUserInt(
        int userId, DataTable table)
    {
        var request = new CartRequest
        {
            UserId = userId,
            Products = [.. table.Rows.Select(r => new CartItem
            {
                Id = int.Parse(r["ProductId"], CultureInfo.InvariantCulture),
                Quantity = int.Parse(r["Quantity"], CultureInfo.InvariantCulture)
            })]
        };

        await cartsApi.AddCartAsync(request);
    }

    [Then("the cart should contain {int} products")]
    public void ThenTheCartShouldContainIntProducts(int count)
    {
        var cart = context.Get<Cart>(ContextKeys.Cart);

        Assert.Multiple(() =>
        {
            Assert.That(cart.Products, Has.Count.EqualTo(count));
            Assert.That(cart.TotalProducts, Is.EqualTo(count));
        });
    }

   
    [Then("the total discounted percentage should be consistent with the cart totals")]
    public void ThenTheTotalDiscountedPercentageShouldBeConsistentWithTheCartTotals()
    {
        var cart = context.Get<Cart>(ContextKeys.Cart);

        Assert.That(cart.Total, Is.GreaterThan(0),
            "Cart total must be greater than zero.");

        Assert.That(cart.DiscountedTotal, Is.GreaterThan(0),
            "Discounted cart total must be greater than zero.");

        // Calculate the discount percentage using the cart response.
        var discountAmount = cart.Total - cart.DiscountedTotal;

        var discountPercentage =
            (discountAmount / cart.Total) * 100;

        TestContext.Out.WriteLine(
            $"Original total: {cart.Total:F2}");

        TestContext.Out.WriteLine(
            $"Discounted total: {cart.DiscountedTotal:F2}");

        TestContext.Out.WriteLine(
            $"Discount amount: {discountAmount:F2}");

        TestContext.Out.WriteLine(
            $"Total discounted percentage: {discountPercentage:F2}%");

        Assert.Multiple(() =>
        {
            Assert.That(
                discountAmount,
                Is.GreaterThan(0),
                "The cart should have a discount.");

            Assert.That(
                discountPercentage,
                Is.GreaterThan(0).And.LessThan(100),
                "The total discounted percentage should be between 0 and 100.");

            Assert.That(
                cart.Products.Sum(p => p.Total),
                Is.EqualTo(cart.Total).Within(0.05),
                "Sum of product totals should match the cart total.");

            Assert.That(
                cart.Products.Sum(p => p.DiscountedPrice),
                Is.EqualTo(cart.DiscountedTotal).Within(0.05),
                "Sum of discounted product prices should match the cart discounted total.");
        });
    }


    [When("I delete cart {int}")]
    public async Task WhenIDeleteCartInt(int id)
    {
        await cartsApi.DeleteCartAsync(id);
    }

    [Then("the cart {int} should be marked as deleted")]
    public void ThenTheCartIntShouldBeMarkedAsDeleted(int id)
    {
        var cart = context.Get<Cart>(ContextKeys.Cart);

        Assert.Multiple(() =>
        {
            Assert.That(cart.Id, Is.EqualTo(id));
            Assert.That(cart.IsDeleted, Is.True);
            Assert.That(cart.DeletedOn, Is.Not.Null);
        });
    }
}
