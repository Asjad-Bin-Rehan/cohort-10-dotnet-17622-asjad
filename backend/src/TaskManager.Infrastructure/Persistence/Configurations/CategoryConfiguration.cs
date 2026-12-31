using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.Name).IsUnique();
        builder.Property(c => c.Description).HasMaxLength(250);

        builder.HasData(
            new Category { Id = 1, Name = "Work", Description = "Work and job related tasks" },
            new Category { Id = 2, Name = "Personal", Description = "Personal errands and goals" },
            new Category { Id = 3, Name = "Learning", Description = "Courses, reading and practice" },
            new Category { Id = 4, Name = "Health", Description = "Exercise, appointments and wellbeing" });
    }
}
