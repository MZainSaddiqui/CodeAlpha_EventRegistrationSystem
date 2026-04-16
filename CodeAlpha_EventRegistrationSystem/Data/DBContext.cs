using Microsoft.EntityFrameworkCore;
using EventRegistrationSystem.Models;

namespace EventRegistrationSystem.Data
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<User> User { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Registration> Registration { get; set; }
    }
}