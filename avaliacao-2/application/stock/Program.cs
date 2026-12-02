using RabbitMQ.Client;
using stock.GraphQL;
using stock.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("STOCK_URLS") ?? "http://localhost:5081");
builder.Services
    .AddGraphQLServer()
    .AddQueryType<StockQuery>();

var factory = new ConnectionFactory
{
    HostName = "localhost",
    UserName = "admin",
    Password = "admin"
};

var stockService = await StockService.CreateAsync(factory);
await stockService.StartConsumingAsync();

var app = builder.Build();
app.MapGraphQL("/graphql");

await app.RunAsync();
