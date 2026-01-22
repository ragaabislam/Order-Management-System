namespace Order_Management_System.DTOs
{
    public class InvoiceResponseDto
    {
        public int InvoiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderResponseDto Order { get; set; }
    }
}
