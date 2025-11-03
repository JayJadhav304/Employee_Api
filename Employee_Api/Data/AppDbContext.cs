using System.Collections.Generic;
using Employee_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
