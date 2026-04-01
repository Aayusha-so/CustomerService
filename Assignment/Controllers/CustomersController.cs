using Assignment;
using Assignment.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace Assignment.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class CustomersController : ControllerBase
    {

        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        [ApiController]
        [Route("[Controller]")]
        public class CustomerController : ControllerBase
        {
            private readonly AppDbContext db;
            public CustomerController(AppDbContext db) => this.db = db;

            [HttpGet("all")]
            public async Task<IActionResult> GetAll()
            {
                var customers = await db.Customers.ToListAsync();
                return Ok(customers);
            }
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var customer = await db.Customers.FindAsync(id);
                if (customer == null)
                    return NotFound();
                return Ok(customer);
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Customers customer)
            {
                db.Customers.Add(customer);
                await db.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
            }
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, Customers customer)
            {
                if (id != customer.Id)
                    return BadRequest();

                db.Entry(customer).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return Ok(customer);
            }
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var item = await db.Customers.FindAsync(id);

                if (item == null)
                    return NotFound();

                db.Customers.Remove(item);
                await db.SaveChangesAsync();

                return Ok("Deleted successfully");
            }



        }
}
