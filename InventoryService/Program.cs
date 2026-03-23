using DataContracts.MessagingContracts;
using InventoryService.Infrastructure;
using InventoryService.Presentation;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.ComponentModel;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("write", policy =>
        policy.RequireRole("write")
            .RequireAuthenticatedUser()
            .RequireClaim(ClaimTypes.NameIdentifier));


builder.Services.AddDbContext<InventoryDbContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("inventory-db"));
});

builder.Services.AddOptions<SqlTransportOptions>()
    .Configure(opt => opt.ConnectionString = builder.Configuration.GetConnectionString("servicebus"));

builder.Services.AddPostgresMigrationHostedService();
builder.Services.AddMassTransit(x =>
{
    x.AddRequestClient<CheckProducktExistsRequest>();
    x.UsingPostgres((context, config) =>
    {
        config.ConfigureEndpoints(context);

    });
});

builder.Services.AddHttpClient("ProductsAPI", client => client.BaseAddress = new Uri("https+http://products-api"));

builder.Services.AddOpenApi();

builder.Services.AddValidation();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseExceptionHandler(exceptionHandlerApp
    => exceptionHandlerApp.Run(async context
        => await Results.Problem()
                     .ExecuteAsync(context)));

app.UseStatusCodePages(async statusCodeContext
    => await Results.Problem(statusCode: statusCodeContext.HttpContext.Response.StatusCode)
                 .ExecuteAsync(statusCodeContext.HttpContext));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/docs", opt =>
    {
        opt.Theme = ScalarTheme.DeepSpace;
    });

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

app.MapPost("inventory", InventoryEndpoints.CreateInventory).RequireAuthorization("write");

app.Run();
