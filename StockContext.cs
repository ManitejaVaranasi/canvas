using Microsoft.EntityFrameworkCore;
using StockAnalysis.API.Models;

namespace StockAnalysis.API.Data
{
    public class StockContext : DbContext
    {
        public StockContext(DbContextOptions<StockContext> options) : base(options) { }
        
        public DbSet<Stock> Stocks { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stock>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Ticker).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.Open).HasPrecision(18, 2);
                entity.Property(e => e.High).HasPrecision(18, 2);
                entity.Property(e => e.Low).HasPrecision(18, 2);
                entity.Property(e => e.Close).HasPrecision(18, 2);
                entity.Property(e => e.Volume).IsRequired();
                
                entity.HasIndex(e => e.Ticker);
                entity.HasIndex(e => e.Date);
                entity.HasIndex(e => new { e.Ticker, e.Date }).IsUnique();
            });
        }
    }
}