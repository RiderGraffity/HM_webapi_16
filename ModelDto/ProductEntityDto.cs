using HM_webapi_7.Model;
using System.ComponentModel.DataAnnotations;
namespace HM_webapi_7.ModelDto
{
    public class ProductEntityDto
    {
        [Required]
        [StringLength(100 , MinimumLength = 2)]
        public string Name { get; set; }
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a positive value")]
        public int Quantity { get; set; }

        public List<ProductImageEntity> Images { get; set; } = new();

        public ProductEntityDto(string name, string description, decimal price, int quantity)
        {
            Name = name;
            Description = description;
            Price = price;
            Quantity = quantity;
        }
    }
}
