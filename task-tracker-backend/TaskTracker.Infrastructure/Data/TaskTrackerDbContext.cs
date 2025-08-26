using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;

namespace TaskTracker.Infrastructure.Data
{
    public class TaskTrackerDbContext(DbContextOptions<TaskTrackerDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Objective> Objectives { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.Name).IsUnique();
                entity.Property(u => u.Role).HasConversion<string>();
            });


            // Project
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasOne(p => p.Owner)
                    .WithMany()
                    .HasForeignKey("OwnerId");
                
                entity.Property(p => p.Status).HasConversion<string>();
            });

            // Objective
            modelBuilder.Entity<Objective>(entity =>
            {
                entity.HasOne(o => o.Project)
                    .WithMany(p => p.Objectives)
                    .HasForeignKey(o => o.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
    
                entity.HasOne(o => o.Assignee)
                    .WithMany()
                    .HasForeignKey(o => o.AssigneeId)
                    .OnDelete(DeleteBehavior.Restrict);
    
                entity.HasOne(o => o.Reporter)
                    .WithMany()
                    .HasForeignKey(o => o.ReporterId)
                    .OnDelete(DeleteBehavior.Restrict);
    
                entity.Property(o => o.Priority).HasConversion<string>();
                entity.Property(o => o.Status).HasConversion<string>();
            });
            // Notification
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasOne(n => n.User)
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
    
                entity.Property(n => n.Type).HasConversion<string>();
                entity.HasIndex(n => n.UserId);
                entity.HasIndex(n => n.IsRead);
                entity.HasIndex(n => n.CreatedAt);
            });

            
        }
    }
}