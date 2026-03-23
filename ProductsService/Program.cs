using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using ProductsService.Infrastructure;
using ProductsService.Presentation;
using ProductsService.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddDbContext<ProductsDbContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("products-db"));
});

builder.Services.AddOptions<SqlTransportOptions>()
    .Configure(opt => opt.ConnectionString = builder.Configuration.GetConnectionString("servicebus"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("write", policy =>
    policy.RequireRole("write"))
    .AddPolicy("read", policy =>
    policy.RequireRole("read"));

builder.Services.AddPostgresMigrationHostedService();
builder.Services.AddMassTransit(x =>
{
    x.UsingPostgres((context, config) =>
    {

        config.ConfigureEndpoints(context);
    });

    x.AddConsumer<ProductInventoryAddedEventConsumer>();
    x.AddConsumer<ProductExistRequestHandler>();
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/docs", opt =>
    {
        opt.Theme = ScalarTheme.DeepSpace;
    });
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductsDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

app.MapGet("/products", ProductsEndpoint.GetProducts).RequireAuthorization("read");
app.MapPost("/products", ProductsEndpoint.PostProduct).RequireAuthorization("write");

app.Run();
