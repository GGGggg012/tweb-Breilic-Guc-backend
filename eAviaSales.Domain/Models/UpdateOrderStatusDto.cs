using System.ComponentModel.DataAnnotations;

namespace eAviaSales.Domain.Models
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
