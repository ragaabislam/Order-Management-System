using System.ComponentModel.DataAnnotations;

namespace Order_Management_System.DTOs
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; }
    }
}
