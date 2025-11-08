using Microsoft.EntityFrameworkCore;
using SanchezDiego.Models;
using System;

namespace MVCEFCC.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}