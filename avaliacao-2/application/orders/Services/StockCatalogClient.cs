using System.Net.Http.Json;
using System.Text.Json;
using orders.Models;

namespace orders.Services;

/// <summary>
/// Cliente GraphQL usado pelo MS Principal para consultar produtos disponíveis no MS Estoque.
/// </summary>
public sealed class StockCatalogClient(HttpClient httpClient)
{
    private const string ProductsQuery = """
        query {
          products {
            id
            category
            name
            price
            stock
          }
        }
        """;

    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<CatalogProduct>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "/graphql",
            new { query = ProductsQuery },
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<GraphQlResponse<StockProductsData>>(
            ReadOptions,
            cancellationToken);

        if (payload is null)
        {
            throw new HttpRequestException("Resposta inválida do serviço de estoque.");
        }

        if (payload.Errors is { Count: > 0 })
        {
            var message = string.Join("; ", payload.Errors.Select(error => error.Message));
            throw new HttpRequestException($"Erro GraphQL no serviço de estoque: {message}");
        }

        return payload.Data?.Products ?? [];
    }

    private sealed record GraphQlResponse<T>(T? Data, List<GraphQlError>? Errors);
    private sealed record GraphQlError(string Message);
    private sealed record StockProductsData(List<CatalogProduct>? Products);
}
