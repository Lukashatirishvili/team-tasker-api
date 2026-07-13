using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeamTasker.Domain.Entities;

namespace TeamTasker.Infrastructure.Configurations;

public sealed class CommentConfiguration
    : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comments");

        builder.HasKey(comment => comment.Id);

        builder.Property(comment => comment.Id)
            .ValueGeneratedNever();

        builder.Property(comment => comment.TaskItemId)
            .IsRequired();

        builder.Property(comment => comment.AuthorId)
            .IsRequired();

        builder.Property(comment => comment.Content)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(comment => comment.CreatedAtUtc)
            .IsRequired();

        builder.Property(comment => comment.UpdatedAtUtc);

        builder.HasOne<TaskItem>()
            .WithMany()
            .HasForeignKey(comment => comment.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(comment => new
        {
            comment.TaskItemId,
            comment.CreatedAtUtc
        });

        builder.HasIndex(comment => comment.AuthorId);
    }
}