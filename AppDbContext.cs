using Microsoft.EntityFrameworkCore;
using sajanaproject.Models;
using Sajanaproject.models;

namespace Sajanaproject.Data
{
    public class AppDbContext : DbContext
    {
        // Notice BOTH the parameter type AND the base mapping pass the generic argument
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Employee> employee { get; set; }
         
        public DbSet<Class> Class { get; set; }
        public DbSet<Studenttbl> Studenttbl { get; set; }
    }
}