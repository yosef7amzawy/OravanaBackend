using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Oravana.Domain.Entities;

namespace Oravana.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Service> Services { get; set; }

    public DbSet<PortfolioItem> PortfolioItems { get; set; }

    public DbSet<ContactMessage> ContactMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Service>().ToTable("Services");
        builder.Entity<PortfolioItem>().ToTable("PortfolioItems");
        builder.Entity<ContactMessage>().ToTable("ContactMessages");

        builder.Entity<Service>().HasData(
            new Service
            {
                Id = 1,
                Title = "Web Development",
                Description = "بناء مواقع ويب احترافية وسريعة",
                Icon = "code",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            new Service
            {
                Id = 2,
                Title = "Mobile Apps",
                Description = "تطوير تطبيقات Android و iOS",
                Icon = "smartphone",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            new Service
            {
                Id = 3,
                Title = "UI/UX Design",
                Description = "تصميم واجهات عصرية سهلة الاستخدام",
                Icon = "palette",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}