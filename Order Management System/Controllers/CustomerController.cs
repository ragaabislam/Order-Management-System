using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Management_System.DTOs;
using Order_Management_System.Models;
using Order_Management_System.Services;
using Order_Management_System.Repositories;

[ApiController]
[Route("api/customers")]
[Authorize]
public class CustomerController : ControllerBase
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IOrderService _orderService;

    public CustomerController(ICustomerRepository customerRepository, IOrderService orderService)
    {
        _customerRepository = customerRepository;
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto customerDto)
    {
        try
        {
            // Check if email already exists
            var existingCustomer = await _customerRepository.GetByEmailAsync(customerDto.Email);
            if (existingCustomer != null)
                return BadRequest(new { message = "Email already exists" });

            var customer = new Customer
            {
                Name = customerDto.Name,
                Email = customerDto.Email
            };

            var createdCustomer = await _customerRepository.AddAsync(customer);
            return CreatedAtAction(nameof(GetCustomerOrders), new { customerId = createdCustomer.CustomerId }, createdCustomer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{customerId}/orders")]
    public async Task<IActionResult> GetCustomerOrders(int customerId)
    {
        try
        {
            var orders = await _orderService.GetCustomerOrdersAsync(customerId);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
