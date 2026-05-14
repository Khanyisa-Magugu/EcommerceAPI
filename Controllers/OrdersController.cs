using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound("Order not found");
            return Ok(order);
        }

        [HttpPost]
public async Task<IActionResult> Create([FromBody] Order order)
{
    order.TotalAmount = order.Items.Sum(i => i.Price * i.Quantity);
    order.Status = "Pending";

    _context.Orders.Add(order);
    await _context.SaveChangesAsync();
    
    return Ok(new { message = "Order placed successfully", orderId = order.Id });
}

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound("Order not found");

            order.Status = status;
            await _context.SaveChangesAsync();
            return Ok(order);
        }
    }
}