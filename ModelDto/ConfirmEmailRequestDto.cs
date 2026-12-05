using System.ComponentModel.DataAnnotations;

namespace HM_webapi_7.ModelDto
{
    public class ConfirmEmailRequestDto
    {
        [Required(ErrorMessage = "Code is required")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Code must consist of 6 digits")]
        public string Code { get; set; } = string.Empty;
    }
}
