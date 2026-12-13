using StaProject.Api;
using StaProject.Models;
using StaProject.Utilities;
using Reqnroll;
using RestSharp;

namespace StaProject.Services;

public sealed class CartsApi(ApiClient client, ScenarioContext context) : ApiService(client)
{
    /// <summary>
    /// Creates a cart containing the supplied products.
    /// </summary>
    public async Task<Cart> AddCartAsync(CartRequest request)
    {
        var response = await Client.SendAsync("carts/add", Method.Post, request);

        EnsureSuccessful(response, "Adding cart");

        var cart = ApiClient.Parse<Cart>(response);

        context[ContextKeys.Cart] = cart;

        return cart;
    }

    /// <summary>
    /// Deletes a cart by its ID.
    /// DummyJSON returns a simulated deletion response.
    /// </summary>
    public async Task<Cart> DeleteCartAsync(int id)
    {
        var response = await Client.SendAsync( $"carts/{id}", Method.Delete);

        EnsureSuccessful(response, "Deleting cart");

        var cart = ApiClient.Parse<Cart>(response);

        context[ContextKeys.Cart] = cart;

        return cart;
    }

 
}