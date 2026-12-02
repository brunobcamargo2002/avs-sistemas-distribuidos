using stock.Data;
using stock.Models;

namespace stock.GraphQL;

public sealed class StockQuery
{
    public List<CatalogProduct> GetProducts() => ProductCatalog.ListActiveProducts();
}
