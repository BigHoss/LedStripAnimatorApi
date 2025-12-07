using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Data;

public class LedAnimatorDbContext : IdentityDbContext<ApplicationUser>
{
    public LedAnimatorDbContext(DbContextOptions<LedAnimatorDbContext> options)
        : base(options)
    {
    }

    public DbSet<WledDevice> Devices => Set<WledDevice>();
    public DbSet<DeviceSegment> Segments => Set<DeviceSegment>();
    public DbSet<Effect> Effects => Set<Effect>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistItem> PlaylistItems => Set<PlaylistItem>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // WledDevice configuration
        builder.Entity<WledDevice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired();
            entity.HasIndex(e => e.IpAddress).IsUnique();
            entity.HasMany(e => e.Segments)
                  .WithOne(s => s.Device)
                  .HasForeignKey(s => s.DeviceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // DeviceSegment configuration
        builder.Entity<DeviceSegment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => new { e.DeviceId, e.SortOrder });
        });

        // Effect configuration
        builder.Entity<Effect>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PrimaryColor).HasMaxLength(9);
            entity.Property(e => e.SecondaryColor).HasMaxLength(9);
            entity.Property(e => e.TertiaryColor).HasMaxLength(9);
            entity.Property(e => e.CustomParameters).HasColumnType("jsonb");
        });

        // Playlist configuration
        builder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.EndStateEffect)
                  .WithMany()
                  .HasForeignKey(e => e.EndStateEffectId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasMany(e => e.Items)
                  .WithOne(i => i.Playlist)
                  .HasForeignKey(i => i.PlaylistId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PlaylistItem configuration
        builder.Entity<PlaylistItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.PlaylistId, e.SortOrder });
            entity.HasOne(e => e.Effect)
                  .WithMany()
                  .HasForeignKey(e => e.EffectId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ApiKey configuration
        builder.Entity<ApiKey>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.KeyHash).HasMaxLength(256).IsRequired();
            entity.Property(e => e.KeyPrefix).HasMaxLength(8).IsRequired();
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Scopes).HasMaxLength(500);
            entity.HasIndex(e => e.KeyPrefix);
        });
    }
}
