using HM_webapi_7.Cqrs.Abstractions;

namespace HM_webapi_7.Cqrs.Products.Commands
{
    public class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, bool>
    {
        private readonly ProductsDbContext _dbContext;
        private readonly ILogger<UpdateProductCommandHandler> _logger;

        public UpdateProductCommandHandler(ProductsDbContext dbContext, ILogger<UpdateProductCommandHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public bool Handle(UpdateProductCommand command)
        {
            var dto = command.Product;
            var product = _dbContext.Products.Find(dto.Id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update.", dto.Id);
                return false;
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            _dbContext.SaveChanges();

            _logger.LogInformation("Updated product with ID {ProductId} in the database.", dto.Id);
            return true;
        }
    }
}
