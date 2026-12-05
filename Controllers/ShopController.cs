using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.Model;
using HM_webapi_7.ModelDto;
using HM_webapi_7.Authorization;
using HM_webapi_7.Cqrs.Abstractions;
using HM_webapi_7.Cqrs.Products.Commands;
using HM_webapi_7.Cqrs.Products.Queries;
using Microsoft.AspNetCore.Authorization;
namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Authorize(Policy = AuthPolicies.ConfirmedEmail)]
    [Route("api")]
    public class ShopController : ControllerBase
    {
        private readonly IQueryHandler<GetProductsQuery, List<ProductEntity>> _getProducts;
        private readonly ICommandHandler<AddProductCommand, Guid> _addProduct;
        private readonly ICommandHandler<UpdateProductCommand, bool> _updateProduct;
        private readonly ICommandHandler<DeleteProductCommand, bool> _deleteProduct;

        public ShopController(
            IQueryHandler<GetProductsQuery, List<ProductEntity>> getProducts,
            ICommandHandler<AddProductCommand, Guid> addProduct,
            ICommandHandler<UpdateProductCommand, bool> updateProduct,
            ICommandHandler<DeleteProductCommand, bool> deleteProduct)
        {
            _getProducts = getProducts;
            _addProduct = addProduct;
            _updateProduct = updateProduct;
            _deleteProduct = deleteProduct;
        }

        [AllowAnonymous]
        [HttpGet("get-products")]
        public IActionResult GetProducts()
        {
            return Ok(new
            {
                Status = 200,
                data = _getProducts.Handle(new GetProductsQuery()),
                message = "All is ok"
            });
        }

        [HttpPost("add-product")]
        public IActionResult AddProduct([FromBody] ProductEntityDto product)
        {
            var productId = _addProduct.Handle(new AddProductCommand(product));

            return Ok(new
            {
                Status = 200,
                productId,
                message = "Product added successfully"
            });
        }

        [HttpPost("update-product")]
        public IActionResult UpdateProduct([FromBody] UpdateProductDto product)
        {
            if (_updateProduct.Handle(new UpdateProductCommand(product)))
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Product updated successfully"
                });
            }

            return BadRequest(new
            {
                Status = 400,
                message = "Failed to update product"
            });
        }

        [HttpDelete("delete-product/{productId}")]
        public IActionResult DeleteProduct(Guid productId)
        {
            if (productId == Guid.Empty)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Product id must be a non-empty GUID"
                });
            }

            if (_deleteProduct.Handle(new DeleteProductCommand(productId)))
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Product deleted successfully"
                });
            }

            return BadRequest(new
            {
                Status = 400,
                message = "Failed to delete product"
            });
        }
    }
}
