using HM_webapi_7.Cqrs.Abstractions;
using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore;

namespace HM_webapi_7.Cqrs.Products.Queries
{
    public class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, List<ProductEntity>>
    {
        private readonly ProductsDbContext _dbContext;
        private readonly ILogger<GetProductsQueryHandler> _logger;

        public GetProductsQueryHandler(ProductsDbContext dbContext, ILogger<GetProductsQueryHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public List<ProductEntity> Handle(GetProductsQuery query)
        {
            var products = _dbContext.Products.AsNoTracking().ToList();
            var firstImages = _dbContext.ProductImages
                .AsNoTracking()
                .ToList()
                .GroupBy(x => x.ProductId)
                .ToDictionary(x => x.Key, x => x.First());

            foreach (var product in products)
            {
                if (firstImages.TryGetValue(product.Id, out var image))
                {
                    product.Images.Add(image);
                }
            }

            _logger.LogInformation("Retrieved products from the database.");
            return products;
        }
    }
}
