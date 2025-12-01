using Employee.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){ }


        // Entities
        public DbSet<EmployeeMaster> Employees { get; set; }
    }
}
