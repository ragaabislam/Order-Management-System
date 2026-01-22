using Order_Management_System.DTOs;
using Order_Management_System.Models;
using Order_Management_System.Repositories;

namespace Order_Management_System.Services
{
    // Order Service
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto orderDto);
        Task<OrderResponseDto> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();
        Task<IEnumerable<OrderResponseDto>> GetCustomerOrdersAsync(int customerId);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    }

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IDiscountService _discountService;
        private readonly IInvoiceService _invoiceService;
        private readonly IEmailService _emailService;

        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            ICustomerRepository customerRepository,
            IDiscountService discountService,
            IInvoiceService invoiceService,
            IEmailService emailService)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _discountService = discountService;
            _invoiceService = invoiceService;
            _emailService = emailService;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto orderDto)
        {
            // Validate customer exists
            var customer = await _customerRepository.GetByIdAsync(orderDto.CustomerId);
            if (customer == null)
                throw new Exception("Customer not found");

            // Validate stock and calculate total
            decimal subtotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var itemDto in orderDto.OrderItems)
            {
                var product = await _productRepository.GetByIdWithTrackingAsync(itemDto.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {itemDto.ProductId} not found");

                if (product.Stock < itemDto.Quantity)
                    throw new Exception($"Insufficient stock for product {product.Name}");

                var itemTotal = product.Price * itemDto.Quantity;
                subtotal += itemTotal;

                orderItems.Add(new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price,
                    Discount = 0
                });

                // Update stock
                product.Stock -= itemDto.Quantity;
            }

            // Apply discount
            var discount = _discountService.CalculateDiscount(subtotal);
            var totalAmount = subtotal - discount;

            // Apply discount to order items proportionally
            if (discount > 0)
            {
                foreach (var item in orderItems)
                {
                    var itemSubtotal = item.UnitPrice * item.Quantity;
                    item.Discount = (itemSubtotal / subtotal) * discount;
                }
            }

            // Create order
            var order = new Order
            {
                CustomerId = orderDto.CustomerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                PaymentMethod = orderDto.PaymentMethod,
                Status = "Pending",
                OrderItems = orderItems
            };

            var createdOrder = await _orderRepository.AddAsync(order);

            // Generate invoice
            await _invoiceService.GenerateInvoiceAsync(createdOrder.OrderId);

            // Send email notification
            await _emailService.SendOrderConfirmationAsync(customer.Email, createdOrder.OrderId);

            return await GetOrderByIdAsync(createdOrder.OrderId);
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null) return null;

            return MapToOrderResponseDto(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllOrdersWithDetailsAsync();
            return orders.Select(MapToOrderResponseDto);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetCustomerOrdersAsync(int customerId)
        {
            var orders = await _orderRepository.GetCustomerOrdersAsync(customerId);
            return orders.Select(MapToOrderResponseDto);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null) return false;

            var oldStatus = order.Status;
            order.Status = status;
            await _orderRepository.UpdateAsync(order);

            // Send email notification
            await _emailService.SendOrderStatusUpdateAsync(order.Customer.Email, orderId, oldStatus, status);

            return true;
        }

        private OrderResponseDto MapToOrderResponseDto(Order order)
        {
            return new OrderResponseDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer?.Name,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                PaymentMethod = order.PaymentMethod,
                Status = order.Status,
                OrderItems = order.OrderItems?.Select(oi => new OrderItemResponseDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Discount = oi.Discount,
                    Total = (oi.UnitPrice * oi.Quantity) - oi.Discount
                }).ToList()
            };
        }
    }

    // Discount Service
    public interface IDiscountService
    {
        decimal CalculateDiscount(decimal orderTotal);
    }

    public class DiscountService : IDiscountService
    {
        public decimal CalculateDiscount(decimal orderTotal)
        {
            if (orderTotal > 200)
                return orderTotal * 0.10m; // 10% off
            if (orderTotal > 100)
                return orderTotal * 0.05m; // 5% off

            return 0;
        }
    }

    // Invoice Service
    public interface IInvoiceService
    {
        Task<InvoiceResponseDto> GenerateInvoiceAsync(int orderId);
        Task<InvoiceResponseDto> GetInvoiceByIdAsync(int invoiceId);
        Task<IEnumerable<InvoiceResponseDto>> GetAllInvoicesAsync();
    }

    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IOrderRepository _orderRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository, IOrderRepository orderRepository)
        {
            _invoiceRepository = invoiceRepository;
            _orderRepository = orderRepository;
        }

        public async Task<InvoiceResponseDto> GenerateInvoiceAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null)
                throw new Exception("Order not found");

            var invoice = new Invoice
            {
                OrderId = orderId,
                InvoiceDate = DateTime.UtcNow,
                TotalAmount = order.TotalAmount
            };

            var createdInvoice = await _invoiceRepository.AddAsync(invoice);
            return await GetInvoiceByIdAsync(createdInvoice.InvoiceId);
        }

        public async Task<InvoiceResponseDto> GetInvoiceByIdAsync(int invoiceId)
        {
            var invoice = await _invoiceRepository.GetInvoiceWithOrderAsync(invoiceId);
            if (invoice == null) return null;

            return MapToInvoiceResponseDto(invoice);
        }

        public async Task<IEnumerable<InvoiceResponseDto>> GetAllInvoicesAsync()
        {
            var invoices = await _invoiceRepository.GetAllInvoicesWithOrdersAsync();
            return invoices.Select(MapToInvoiceResponseDto);
        }

        private InvoiceResponseDto MapToInvoiceResponseDto(Invoice invoice)
        {
            return new InvoiceResponseDto
            {
                InvoiceId = invoice.InvoiceId,
                OrderId = invoice.OrderId,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                Order = invoice.Order != null ? new OrderResponseDto
                {
                    OrderId = invoice.Order.OrderId,
                    CustomerId = invoice.Order.CustomerId,
                    CustomerName = invoice.Order.Customer?.Name,
                    OrderDate = invoice.Order.OrderDate,
                    TotalAmount = invoice.Order.TotalAmount,
                    PaymentMethod = invoice.Order.PaymentMethod,
                    Status = invoice.Order.Status,
                    OrderItems = invoice.Order.OrderItems?.Select(oi => new OrderItemResponseDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product?.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        Discount = oi.Discount,
                        Total = (oi.UnitPrice * oi.Quantity) - oi.Discount
                    }).ToList()
                } : null
            };
        }
    }

    // Email Service (Mock)
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(string email, int orderId);
        Task SendOrderStatusUpdateAsync(string email, int orderId, string oldStatus, string newStatus);
    }

    public class EmailService : IEmailService
    {
        public async Task SendOrderConfirmationAsync(string email, int orderId)
        {
            // Mock email sending
            await Task.Run(() =>
                Console.WriteLine($"Email sent to {email}: Order #{orderId} has been confirmed."));
        }

        public async Task SendOrderStatusUpdateAsync(string email, int orderId, string oldStatus, string newStatus)
        {
            // Mock email sending
            await Task.Run(() =>
                Console.WriteLine($"Email sent to {email}: Order #{orderId} status changed from {oldStatus} to {newStatus}."));
        }
    }
}