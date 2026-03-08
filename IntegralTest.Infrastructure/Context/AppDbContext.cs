using IntegralTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IntegralTest.Infrastructure.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Merchant> Merchants { get; set; }
        public DbSet<Establishment> Establishments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuración de la relación entre Merchant y Establishment
            modelBuilder.Entity<Merchant>()
                .ToTable("Merchants", b => b.UseSqlOutputClause(false))
                .HasMany(m => m.EstablishmentList)
                .WithOne(e => e.Merchant)
                .HasForeignKey(e => e.MerchantId);
        }
    }
}
