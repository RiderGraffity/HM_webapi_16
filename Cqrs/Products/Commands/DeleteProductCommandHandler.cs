using HM_webapi_7.Cqrs.Abstractions;

namespace HM_webapi_7.Cqrs.Products.Commands
{
    public class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, bool>
    {
        private readonly ProductsDbContext _dbContext;
        private readonly ILogger<DeleteProductCommandHandler> _logger;

        public DeleteProductCommandHandler(ProductsDbContext dbContext, ILogger<DeleteProductCommandHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public bool Handle(DeleteProductCommand command)
        {
            var product = _dbContext.Products.Find(command.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for deletion.", command.ProductId);
                return false;
            }

            _dbContext.Products.Remove(product);
            _dbContext.SaveChanges();

            _logger.LogInformation("Deleted product with ID {ProductId} from the database.", command.ProductId);
            return true;
        }
    }
}
