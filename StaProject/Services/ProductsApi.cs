using StaProject.Api;
using StaProject.Models;
using StaProject.Utilities;
using Reqnroll;
using RestSharp;

namespace StaProject.Services;

public class ProductsApi(ApiClient client, ScenarioContext context) : ApiService(client)
{
    public async Task<ProductsResponse> SearchAsync(string term)
    {
        var response = await Client.SendAsync(
            "products/search",
            Method.Get,
            query: new Dictionary<string, string>
            {
                ["q"] = term
            });

        EnsureSuccessful(response, "Retrieved products");

        var result = ApiClient.Parse<ProductsResponse>(response);
        context[ContextKeys.ProductsResult] = result;

        return result;
    }

    /// <summary>
    /// Pagination request using limit and skip, optionally selecting fields.
    /// </summary>
    public async Task<ProductsResponse> GetPageAsync(
        int limit, int skip, string? select = null)
    {
        var query = new Dictionary<string, string>
        {
            ["limit"] = limit.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["skip"] = skip.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };

        if (!string.IsNullOrWhiteSpace(select))
        {
            query["select"] = select;
        }

        var response = await Client.SendAsync(
            "products",
            Method.Get,
            query: query);

        EnsureSuccessful(response, "Retrieved products");

        var result = ApiClient.Parse<ProductsResponse>(response);
        context[ContextKeys.ProductsResult] = result;

        return result;
    }

    public async Task<Product> UpdateTitleAsync(int id, string title)
    {
        var response = await Client.SendAsync(
            $"products/{id}",
            Method.Put,
            new { title });

        EnsureSuccessful(response, "Updated title");

        var product = ApiClient.Parse<Product>(response);
        context[ContextKeys.UpdatedProduct] = product;

        return product;
    }
    
}
