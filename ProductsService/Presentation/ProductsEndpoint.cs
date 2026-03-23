using DataContracts.ProductsService;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsService.Infrastructure;
using ProductsService.Model;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Xml.Linq;

namespace ProductsService.Presentation;

internal static class ProductsEndpoint
{
    public static async Task<IResult> GetProducts(
        ProductsDbContext dbContext,
        HttpContext httpContext,
        ILoggerFactory loggerFactory)
    {
        var logger = loggerFactory.CreateLogger(nameof(GetProducts));
        logger.LogInformation("Started processing {RequestID}", httpContext.TraceIdentifier);

        IEnumerable<ProductResponse> products = dbContext.Products.ToList().Select(x => new ProductResponse(x.Id, x.Name, x.Description, x.Price, x.Amount, x.CreatedAt, x.UpdatedAt));

        return TypedResults.Ok(products);
    }

    public static async Task<IResult> PostProduct(
        [FromBody] PostProductRequest request,
        ProductsDbContext dbContext,
        HttpContext httpContext,
        ILoggerFactory loggerFactory
        )
    {
        var logger = loggerFactory.CreateLogger(nameof(GetProducts));
        logger.LogInformation("Started processing {RequestID}", httpContext.TraceIdentifier);

        if (string.IsNullOrWhiteSpace(httpContext.User.Identity?.Name))
        {
            logger.LogError("User name could not be extracted from token in {RequestID}", httpContext.TraceIdentifier);
            return TypedResults.Problem(detail: $"Invalid token.",
                        title: "Invalid token.",
                        statusCode: (int)HttpStatusCode.Unauthorized);
        }

        var newProduct = new Product()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description ?? "",
            Price = request.Price,
            Amount = request.Amount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.Products.Add(newProduct);
        dbContext.SaveChanges();

        logger.LogInformation("Saved product {name} with {id} at {createdAt}, with price {price} and amount {amount}.",
            newProduct.Name, newProduct.Id, newProduct.CreatedAt, newProduct.Price, newProduct.Amount);

        string uri = $"{httpContext.Request.GetEncodedUrl()}/{newProduct.Id}";
        return TypedResults.Created(uri, newProduct.Id);
    }
}