using DataContracts.MessagingContracts;
using MassTransit;
using ProductsService.Infrastructure;
using ProductsService.Model;

namespace ProductsService.Services;

public class ProductExistRequestHandler(ProductsDbContext dbContext, ILogger<ProductExistRequestHandler> logger) : IConsumer<CheckProducktExistsRequest>
{
    public async Task Consume(ConsumeContext<CheckProducktExistsRequest> context)
    {
        logger.LogInformation("Processing request:{requestId} check for {productId}", context.CorrelationId, context.Message.Guid);

        Product? product = dbContext.Products.Find(context.Message.Guid);

        await context.RespondAsync<CheckProductExistResponse>(new(product is not null));
    }
}
