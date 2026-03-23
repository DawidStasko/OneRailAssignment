using DataContracts.InventoryService;
using DataContracts.MessagingContracts;
using InventoryService.Infrastructure;
using InventoryService.Model;
using MassTransit;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace InventoryService.Presentation;

public static class InventoryEndpoints
{
    public static async Task<IResult> CreateInventory(
        [FromBody] PostInventoryRequest requestBody,
        HttpContext context,
        InventoryDbContext dbContext,
        IPublishEndpoint enpoint,
        IRequestClient<CheckProducktExistsRequest> checkProductExistClient,
        ILoggerFactory loggerFactory)
    {
        var logger = loggerFactory.CreateLogger(nameof(CreateInventory));
        logger.LogInformation("Started processing {RequestID}", context.TraceIdentifier);
        if (string.IsNullOrWhiteSpace(context.User.Identity?.Name))
        {
            logger.LogError("User name could not be extracted from token in {RequestID}", context.TraceIdentifier);
            return TypedResults.Problem(detail: $"Invalid token.",
                        title: "Invalid token.",
                        statusCode: (int)HttpStatusCode.Unauthorized);
        }

        var productsResponse = await checkProductExistClient.GetResponse<CheckProductExistResponse>(new(requestBody.ProductId));
        switch (productsResponse?.Message.Exists)
        {
            case true:
                break;
            case false:
                {
                    logger.LogWarning("Product {productId} not found.", requestBody.ProductId);
                    return TypedResults.Problem(
                        detail: $"Product with Product ID: {requestBody.ProductId} was not found.",
                        title: "Product not found.",
                        statusCode: (int)HttpStatusCode.NotFound);
                }
            default:
                {
                    logger.LogError("Error in processing request in ProductsService for {productId}.", requestBody.ProductId);
                    return TypedResults.Problem(
                        detail: $"Error when processing request for: {requestBody.ProductId}.",
                        title: "Internal server error.",
                        statusCode: (int)HttpStatusCode.InternalServerError);
                }
        }

        var inventory = new InventoryItem()
        {
            Id = Guid.CreateVersion7(),
            ProductId = requestBody.ProductId,
            Quantity = requestBody.Quantity,
            AddedAt = DateTime.UtcNow,
            AddedBy = context.User.Identity?.Name!
        };
        await dbContext.AddAsync(inventory);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Saved inventory item {id} for {productId} with quantity: {quantity}. Added at: {addedAt} by: {addedBy}.",
            inventory.Id, inventory.ProductId, inventory.Quantity, inventory.AddedAt, inventory.AddedBy);

        var inventoryAddedEvent = new ProductInventoryAddedEvent()
        {
            EventId = Guid.CreateVersion7(),
            ProductId = requestBody.ProductId,
            Quantity = requestBody.Quantity,
            OccurredAt = inventory.AddedAt
        };
        await enpoint.Publish(inventoryAddedEvent);
        logger.LogInformation("Send event: {eventId} for product: {prductId} at {occuredAt}", inventoryAddedEvent.EventId, inventoryAddedEvent.ProductId, inventoryAddedEvent.OccurredAt);

        //TODO: endpoint to implement. 
        string uri = $"{context.Request.GetEncodedUrl()}/{inventory.Id}";
        return TypedResults.Created<Guid>(uri, inventory.Id);
    }
}

