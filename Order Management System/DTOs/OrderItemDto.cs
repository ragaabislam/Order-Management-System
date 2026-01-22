using System.ComponentModel.DataAnnotations;

namespace Order_Management_System.DTOs
{
    public class OrderItemDto
    {

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
