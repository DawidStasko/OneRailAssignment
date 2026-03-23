using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithHostPort(5432);


var productsDatabase = postgres.AddDatabase("products-db");
var inentoryDatabase = postgres.AddDatabase("inventory-db");
var serviceBuss = postgres.AddDatabase("servicebus");

var productsApi = builder.AddProject<Projects.ProductsService>("products-api")
    .WithReference(productsDatabase).WaitFor(productsDatabase)
    .WithReference(serviceBuss).WaitFor(serviceBuss)
    .WithUrlForEndpoint("https", e =>
    {
        e.DisplayText = "Docs";
        e.Url += "/docs";
    });

var inventoryApi = builder.AddProject<Projects.InventoryService>("inventory-api")
    .WithHttpsEndpoint(5001, name: "public")
    .WithUrlForEndpoint("https", e =>
    {
        e.DisplayText = "Docs";
        e.Url += "/docs";
    })
    .WithReference(inentoryDatabase).WaitFor(inentoryDatabase)
    .WithReference(productsApi).WaitFor(productsApi)
    .WithReference(serviceBuss).WaitFor(serviceBuss);

builder.Build().Run();
