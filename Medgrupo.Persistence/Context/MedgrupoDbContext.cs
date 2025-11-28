using Medgrupo.Domain.Entities;
using Medgrupo.Domain.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Medgrupo.Persistence.Context
{
    public class MedgrupoDbContext : DbContext
    {
        public MedgrupoDbContext(DbContextOptions<MedgrupoDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contato> Contatos { get; set; }        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            if (modelBuilder != null)
            {
                // Fix: Set key for Contato entity, not on ModelBuilder directly
                modelBuilder.Entity<Contato>(entity =>
                {
                    entity.HasKey(c => c.Id);
                    entity.Property(c => c.Id).ValueGeneratedNever();
                });

                base.OnModelCreating(modelBuilder);

                modelBuilder.ApplyQueryFilter<BaseEntity>(x => x.IsDeleted != true);
            }
        }
    }
}