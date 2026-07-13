using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamTasker.Domain.Entities;

namespace TeamTasker.Infrastructure.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");
        
        builder.HasKey(task => task.Id);
        
        builder.Property(task => task.Id)
            .ValueGeneratedNever();

        builder.Property(task => task.ProjectId)
            .IsRequired();

        builder.Property(task => task.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(task => task.Description)
            .HasMaxLength(2000);

        builder.Property(task => task.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(task => task.Priority)
            .HasConversion<int>()
            .IsRequired();
        
        builder.Property(task => task.AssignedUserId);

        builder.Property(task => task.DueDateUtc);

        builder.Property(task => task.CreatedAtUtc)
            .IsRequired();

        builder.Property(task => task.UpdatedAtUtc);
        
        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(task => new
        {
            task.ProjectId,
            task.Status
        });

        builder.HasIndex(task => task.AssignedUserId);
    }
}