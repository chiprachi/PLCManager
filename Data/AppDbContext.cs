using Microsoft.EntityFrameworkCore;
using PlcManager.Models;
using System;
using System.IO;

namespace PlcManager.Data;

public class AppDbContext : DbContext
{
    public DbSet<PlcConnection> PlcConnections { get; set; }
    public DbSet<PlcTag> PlcTags { get; set; }
    public DbSet<TagMapping> TagMappings { get; set; }

    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            // Create stable DB path (AppData)
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PlcManager"
            );

            // Ensure directory exists
            Directory.CreateDirectory(folder);

            var dbPath = Path.Combine(folder, "plc.db");

            options.UseSqlite($"Data Source={dbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PLC Connection Config
        modelBuilder.Entity<PlcConnection>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.IpAddress).IsRequired();
        });

        // PLC Tags Config
        modelBuilder.Entity<PlcTag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TagName).IsRequired();
            entity.Property(e => e.Address).IsRequired();

            entity.HasOne<PlcConnection>()
                  .WithMany()
                  .HasForeignKey(e => e.PlcId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TagMapping>().HasKey(x => x.Id);

        modelBuilder.Entity<TagMapping>()
        .Ignore(x => x.CurrentValue);

        modelBuilder.Entity<TagMapping>()
            .Ignore(x => x.IsActive);
    }
}