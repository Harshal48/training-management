using Microsoft.EntityFrameworkCore;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Training> Trainings => Set<Training>();
    public DbSet<UserTraining> UserTrainings => Set<UserTraining>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.UserName).HasMaxLength(100).IsRequired();
            b.HasIndex(x => x.UserName).IsUnique();
            b.Property(x => x.PasswordHash).IsRequired();
            b.Property(x => x.Role).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Training>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Url).HasMaxLength(500).IsRequired();
            b.Property(x => x.Platform).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<UserTraining>(b =>
        {
            b.HasKey(x => new { x.UserId, x.TrainingId });

            b.HasOne(x => x.User)
                .WithMany(u => u.UserTrainings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Training)
                .WithMany(t => t.UserTrainings)
                .HasForeignKey(x => x.TrainingId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Property(x => x.AssignedAtUtc).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}

