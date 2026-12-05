using HM_webapi_7.ModelDto;
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.ServicesInterfaces.ProductImages;
using HM_webapi_7.Authorization;
using Microsoft.AspNetCore.Authorization;
namespace HM_webapi_7.Controllers
{

    [ApiController]
    [Authorize(Policy = AuthPolicies.ConfirmedEmail)]
    [Route("api")]
    public class ProductImagesController :ControllerBase
    {
        private readonly IDbServis _dbServis; 
        private readonly ILogger<ProductImagesController> _logger;
        private readonly IProductImages _productImagesService;
        private const long MaxImageSizeBytes = 5 * 1024 * 1024;

        public ProductImagesController(IDbServis _dbServis , IProductImages _productImagesService , ILogger<ProductImagesController> _logger )
        {
            this._dbServis = _dbServis;
            this._productImagesService = _productImagesService;
            this._logger = _logger;
        }


        [HttpPost("add-image")]
        public IActionResult AddImage([FromForm] Guid productId, IFormFile image)
        {
            if (productId == Guid.Empty)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Product id must be a non-empty GUID"
                });
            }

            if (image == null || image.Length == 0)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Image not provided"
                });
            }

            if (image.Length > MaxImageSizeBytes)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Image size must not exceed 5 MB"
                });
            }

            if (!string.Equals(image.ContentType, "image/png", StringComparison.OrdinalIgnoreCase)
                || !string.Equals(Path.GetExtension(image.FileName), ".png", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Only PNG images are allowed"
                });
            }

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "img"
            );

            Directory.CreateDirectory(folderPath);

            string fileName = $"{productId}.png";

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            return Ok(new
            {
                Status = 200,
                message = "Image uploaded successfully",
                fileName = fileName
            });
        }




        [HttpDelete("delete-image/{productId}")]
        public IActionResult DeleteImage(Guid productId)
        {
            if (productId == Guid.Empty)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Product id must be a non-empty GUID"
                });
            }

            bool fileDeleted = _productImagesService
                .DeleteProductImageFromServer(productId);

            bool dbDeleted = _dbServis.DeleteProductImage(productId);

            if (fileDeleted)
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Image record deleted successfully",
                    fileDeleted = fileDeleted
                });
            }

            return NotFound(new
            {
                Status = 404,
                message = "Image record not found",
                fileDeleted = fileDeleted
            });
        }

    }
}
