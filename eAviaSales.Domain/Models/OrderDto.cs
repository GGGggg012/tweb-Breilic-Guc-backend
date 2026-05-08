using System;
using System.ComponentModel.DataAnnotations;

namespace eAviaSales.Domain.Models
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
