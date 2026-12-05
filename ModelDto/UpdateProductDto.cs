using System.ComponentModel.DataAnnotations;
using HM_webapi_7.Validation;

namespace HM_webapi_7.ModelDto
{
    public class UpdateProductDto
    {
        [NotEmptyGuid]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a positive value")]
        public int Quantity { get; set; }
    }
}
