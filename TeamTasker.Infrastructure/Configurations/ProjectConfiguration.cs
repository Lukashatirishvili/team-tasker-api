using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamTasker.Domain.Entities;

namespace TeamTasker.Infrastructure.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        
        builder.HasKey(project => project.Id);
        
        builder.Property(project => project.Id).ValueGeneratedNever();
        
        builder.Property(project => project.Name)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(project => project.Description)
            .HasMaxLength(1000);

        builder.Property(project => project.OwnerId)
            .IsRequired();

        builder.Property(project => project.IsArchived)
            .IsRequired();

        builder.Property(project => project.CreatedAtUtc)
            .IsRequired();

        builder.Property(project => project.UpdatedAtUtc);

        builder.HasIndex(project => new
        {
            project.OwnerId,
            project.IsArchived
        });

    }
}