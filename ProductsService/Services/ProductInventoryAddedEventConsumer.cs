using DataContracts.MessagingContracts;
using MassTransit;
using ProductsService.Infrastructure;

namespace ProductsService.Services;

public class ProductInventoryAddedEventConsumer(ILogger<ProductInventoryAddedEventConsumer> logger, ProductsDbContext dbContext) : IConsumer<ProductInventoryAddedEvent>
{
    public Task Consume(ConsumeContext<ProductInventoryAddedEvent> context)
    {
        try
        {
            logger.LogInformation("Processing event: {eventId} with correlationId: {correlationId}", context.Message.EventId, context.CorrelationId);
            var eventProcessed = dbContext.ProcessedEvents.Find(context.Message.EventId);

            if (eventProcessed is not null)
            {
                logger.LogInformation("{eventName} with event id: {id} was already processed.",
                    nameof(ProductInventoryAddedEvent), context.Message.EventId);
                return Task.CompletedTask;
            }

            var product = dbContext.Products.Find(context.Message.ProductId);

            if (product is null)
            {
                logger.LogCritical("Product with ID: {productId} was not found in database.For event: {eventId}, occuredAt: {occuredAt} with quantity: {quantity}",
                    context.Message.ProductId, context.Message.EventId, context.Message.OccurredAt, context.Message.Quantity);
                return Task.CompletedTask;
            }

            product.Amount += context.Message.Quantity;
            product.UpdatedAt = context.Message.OccurredAt;
            dbContext.ProcessedEvents.Add(new(context.Message.EventId));
            dbContext.SaveChanges();

            logger.LogInformation("Update product {productId}. Added {addedQuantity}. New quantity: {quantity}. Occurred at {occurredAt}",
                product.Id, context.Message.Quantity, product.Amount, product.UpdatedAt);

            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Exception was thrown during procesing {eventName} in {eventHandler}.",
                nameof(ProductInventoryAddedEvent), nameof(ProductInventoryAddedEventConsumer));
            return Task.CompletedTask;
        }

    }
}
