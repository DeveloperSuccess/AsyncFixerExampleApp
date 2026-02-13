using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class TestContext : DbContext, ITestContext
    {
        public DbSet<TestEntity> Tests { get; set; }


        public TestContext(DbContextOptions<TestContext> options)
            : base(options)
        {
        }
    }
}
