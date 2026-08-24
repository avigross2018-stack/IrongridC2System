using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetsApi.Data
{
    public class AssetDbContext : DbContext
    {
        public AssetDbContext(DbContextOptions<AssetDbContext> options)
            :base(options){}

        public DbSet<Unit> Units { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetLive> AssetLiveStatus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Asset>(entity =>
            {
                entity.HasOne(e => e.AssetLive)
                        .WithOne(e => e.Asset)
                        .HasForeignKey<AssetLive>(e => e.AssetId)
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
            });

            modelBuilder.Entity<Unit>(entity =>
            {
                entity.HasMany(e => e.Assets)
                    .WithOne(e => e.Unit)
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AssetLive>(entity =>
            {
                entity.HasKey(e => e.AssetId);
            });
        }            
    }
}