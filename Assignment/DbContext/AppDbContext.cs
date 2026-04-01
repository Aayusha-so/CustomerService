using Microsoft.EntityFrameworkCore;
using Assignment.Entities;

namespace Assignment
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Customers> Customers { get; set; }

        public DbSet<Orders> Orders { get; set; }

        public DbSet<Order_Items> Order_Items { get; set; }



    }
}

        


    

