using System.Text.Json;
using HotChocolate;
using orders.Data;
using orders.Models;
using orders.Services;

namespace orders.GraphQL;

public sealed class GatewayQuery
{
    public async Task<List<CatalogProduct>> GetProductsAsync(
        [Service] StockCatalogClient stockClient,
        CancellationToken cancellationToken)
    {
        try
        {
            return await stockClient.GetProductsAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            throw new GraphQLException(ErrorBuilder.New()
                .SetMessage("O serviço de estoque não está disponível.")
                .SetCode("STOCK_UNAVAILABLE")
                .Build());
        }
    }

    public List<Order> GetOrders(string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            throw new GraphQLException(ErrorBuilder.New()
                .SetMessage("Informe o identificador do cliente.")
                .SetCode("INVALID_CUSTOMER_ID")
                .Build());
        }

        return OrderRepository.ListByCustomer(customerId.Trim());
    }
}
