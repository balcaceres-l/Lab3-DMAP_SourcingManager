using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Lab3.Data
{
    public class SourcingDbContextFactory : IDesignTimeDbContextFactory<SourcingDbContext>
    {
        public SourcingDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SourcingDbContext>();
            optionsBuilder.UseSqlite("Data Source=sourcing.db");

            return new SourcingDbContext(optionsBuilder.Options);
        }
    }
}