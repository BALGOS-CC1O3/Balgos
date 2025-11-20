using Framework.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Framework
{
    public class BalgosDbContext : DbContext
    {
        public BalgosDbContext(DbContextOptions<BalgosDbContext> options) : base(options)
        {
        }

        public DbSet<DataItemDto> DataItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DataItemDto>(entity =>
            {
                entity.ToTable("DataItems");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).IsRequired();
            });
        }
    }
}
