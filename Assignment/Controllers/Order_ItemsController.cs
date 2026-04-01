using Assignment.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly AppDbContext db;

        public OrderItemsController(AppDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await db.Order_Items.ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await db.Order_Items.FindAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var items = await db.Order_Items
                .Where(i => i.OrderId == orderId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order_Items item)
        {
            db.Order_Items.Add(item);
            await db.SaveChangesAsync();

            return Ok(item);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, Order_Items updatedItem)
        {
            var item = await db.Order_Items.FindAsync(id);

            if (item == null)
                return NotFound();

            item.OrderId = updatedItem.OrderId;
            item.ProductName = updatedItem.ProductName;
            item.Quantity = updatedItem.Quantity;
            item.UnitPrice = updatedItem.UnitPrice;

            await db.SaveChangesAsync();

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await db.Order_Items.FindAsync(id);

            if (item == null)
                return NotFound();

            db.Order_Items.Remove(item);
            await db.SaveChangesAsync();

            return Ok("Order item deleted");
        }
    }
}