using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using dagomyswebapp.Models;
using dagomyswebapp.Pages;
using System.Text.Json;

namespace dagomyswebapp.Data;

public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }


protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Configure the relationship between Student and ApplicationUser
    modelBuilder.Entity<Student>()
        .Property(s => s.Languages)
        .HasConversion(
            lang => JsonSerializer.Serialize(lang, (JsonSerializerOptions?)null),
            lang => JsonSerializer.Deserialize<List<string>>(lang, (JsonSerializerOptions?)null) ?? new List<string>()
        );
    modelBuilder.Entity<Student>()
        .Property(s => s.Technologies)
        .HasConversion(
            tech => JsonSerializer.Serialize(tech, (JsonSerializerOptions?)null),
            tech => JsonSerializer.Deserialize<List<string>>(tech, (JsonSerializerOptions?)null) ?? new List<string>()
        );
    modelBuilder.Entity<Student>()   
        .HasOne(s => s.User)
        .WithMany() // Assuming one user can have many students, adjust as needed
        .HasForeignKey(s => s.UserId)
        .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior as needed
}
}