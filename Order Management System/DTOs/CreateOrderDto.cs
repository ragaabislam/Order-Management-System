using System.ComponentModel.DataAnnotations;

namespace Order_Management_System.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        public List<OrderItemDto> OrderItems { get; set; }
    }
}
