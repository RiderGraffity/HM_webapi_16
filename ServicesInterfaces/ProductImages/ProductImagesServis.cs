using HM_webapi_7.ServicesInterfaces.Db;
using System.IO;

namespace HM_webapi_7.ServicesInterfaces.ProductImages
{
    public class ProductImagesServis : IProductImages
    {
        private readonly ILogger<DbServis> _logger;
        private readonly IWebHostEnvironment _environment;

        public ProductImagesServis(
            ILogger<DbServis> logger,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public bool DeleteProductImageFromServer(Guid productId)
        {
            string filePath = Path.Combine(
    _environment.ContentRootPath,
    "wwwroot",
    "img",
    $"{productId}.png");

            _logger.LogInformation("Deleting image: {Path}", filePath);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File not found: {Path}", filePath);
                return false;
            }

            File.Delete(filePath);
            Console.WriteLine("Image deleted successfully.");
            _logger.LogInformation("Image deleted successfully: {Path}", filePath);

            return true;
        }
    }
}