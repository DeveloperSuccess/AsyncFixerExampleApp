using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public interface ITestContext
    {
        public DbSet<TestEntity> Tests { get; set; }
    }
}
