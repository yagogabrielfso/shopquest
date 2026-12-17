using ShopQuest.Api;
using ShopQuest.Modules.Catalog;
using ShopQuest.Modules.Catalog.Adapters.Inbound;
using ShopQuest.Modules.Orders;
using ShopQuest.Modules.Orders.Adapters.Inbound;
using ShopQuest.Modules.Payments;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCatalog();
builder.Services.AddOrders();
builder.Services.AddPayments();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

await app.MigrateModulesInDevelopmentAsync();
app.MapCatalogEndpoints();
app.MapOrderEndpoints();

app.Run();
