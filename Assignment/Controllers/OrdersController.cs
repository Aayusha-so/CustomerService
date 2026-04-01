using Assignment.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext db;

        public OrdersController(AppDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await db.Orders.ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await db.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var orders = await db.Orders
                .Where(o => o.CustomerId == customerId)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Orders order)
        {
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            return Ok(order);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, Orders updatedOrder)
        {
            var order = await db.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            order.CustomerId = updatedOrder.CustomerId;
            order.OrderDate = updatedOrder.OrderDate;
            order.TotalAmount = updatedOrder.TotalAmount;
            order.Status = updatedOrder.Status;

            await db.SaveChangesAsync();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await db.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            db.Orders.Remove(order);
            await db.SaveChangesAsync();

            return Ok("Order deleted");
        }
    }
}