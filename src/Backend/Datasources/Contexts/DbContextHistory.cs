using Microsoft.EntityFrameworkCore;
using Datasources.Models;
using System.Reflection;

namespace Datasources.Contexts
{
    public class DbContextHistory : DbContext
    {
        public DbContextHistory(DbContextOptions<DbContextHistory> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
