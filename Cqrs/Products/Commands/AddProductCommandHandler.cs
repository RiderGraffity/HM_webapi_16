using AutoMapper;
using HM_webapi_7.Cqrs.Abstractions;
using HM_webapi_7.Model;

namespace HM_webapi_7.Cqrs.Products.Commands
{
    public class AddProductCommandHandler : ICommandHandler<AddProductCommand, Guid>
    {
        private readonly ProductsDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<AddProductCommandHandler> _logger;

        public AddProductCommandHandler(ProductsDbContext dbContext, IMapper mapper, ILogger<AddProductCommandHandler> logger)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public Guid Handle(AddProductCommand command)
        {
            var product = _mapper.Map<ProductEntity>(command.Product);
            _dbContext.Products.Add(product);
            _dbContext.SaveChanges();
            _logger.LogInformation("Added product with ID {ProductId} to the database.", product.Id);
            return product.Id;
        }
    }
}
