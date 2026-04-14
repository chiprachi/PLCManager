using Microsoft.EntityFrameworkCore;
using PlcManager.Models;
using System;
using System.IO;

namespace PlcManager.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<PlcConnection> PlcConnections { get; set; }
        public DbSet<PlcTag> PlcTags { get; set; }
        public DbSet<TagMapping> TagMappings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                // ✅ Stable DB path (AppData)
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "PlcManager"
                );

                Directory.CreateDirectory(folder);

                var dbPath = Path.Combine(folder, "plc.db");

                options.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ================= PLC CONNECTION =================
            modelBuilder.Entity<PlcConnection>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired();

                entity.Property(e => e.IpAddress)
                      .IsRequired();

                entity.Property(e => e.Rack);
                entity.Property(e => e.Slot);

                // 🔥 One PLC → Many Tags
                entity.HasMany(e => e.Tags)
                      .WithOne(t => t.Plc)
                      .HasForeignKey(t => t.PlcId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ================= PLC TAG =================
            modelBuilder.Entity<PlcTag>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.TagName)
                      .IsRequired();

                entity.Property(e => e.Address)
                      .IsRequired();

                entity.Property(e => e.DataType)
                      .IsRequired();

                // 🔥 Prevent duplicate Tag per PLC
                entity.HasIndex(e => new { e.PlcId, e.TagName })
                      .IsUnique();
            });

            // ================= TAG MAPPING =================
            modelBuilder.Entity<TagMapping>(entity =>
            {
                entity.HasKey(e => e.Id);

                // FROM
                entity.HasOne(e => e.FromPlc)
                      .WithMany()
                      .HasForeignKey(e => e.FromPlcId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.FromTag)
                      .WithMany()
                      .HasForeignKey(e => e.FromTagId)
                      .OnDelete(DeleteBehavior.Restrict);

                // TO
                entity.HasOne(e => e.ToPlc)
                      .WithMany()
                      .HasForeignKey(e => e.ToPlcId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ToTag)
                      .WithMany()
                      .HasForeignKey(e => e.ToTagId)
                      .OnDelete(DeleteBehavior.Restrict);

                // 🔥 Ignore runtime-only properties
                entity.Ignore(e => e.CurrentValue);
                entity.Ignore(e => e.IsActive);
            });
        }
    }
}