using System.Text.Json;
using orders.Services;

namespace orders.Endpoints;

/// <summary>
/// Repassa ao front o catálogo consultado via GraphQL no ms-estoque (rota legada até o Passo 6).
/// </summary>
public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", async (StockCatalogClient stockClient, CancellationToken cancellationToken) =>
        {
            try
            {
                var products = await stockClient.GetProductsAsync(cancellationToken);
                return Results.Ok(products);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
            {
                return Results.Problem("O serviço de estoque não está disponível.", statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        });

        return group;
    }
}
