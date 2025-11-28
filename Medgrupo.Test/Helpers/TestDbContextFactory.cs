using Medgrupo.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Medgrupo.Test.Helpers
{
    public static class TestDbContextFactory
    {
        public static MedgrupoDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<MedgrupoDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new MedgrupoDbContext(options);
        }
    }
}