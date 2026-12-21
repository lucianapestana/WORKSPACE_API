using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Persistence.Configurations;

internal sealed class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.ToTable("Workspaces");
        builder.HasKey(workspace => workspace.Id);
        builder.Property(workspace => workspace.Id).UseIdentityColumn();
        builder.Property(workspace => workspace.Name).HasMaxLength(160).IsRequired();
        builder.Property(workspace => workspace.Description).HasMaxLength(2000).IsRequired();
        builder.Property(workspace => workspace.Address).HasMaxLength(500).IsRequired();
        builder.Property(workspace => workspace.IsPublished).IsRequired();
        builder.Property(workspace => workspace.CreatedAtUtc).IsRequired();

        builder.HasMany(workspace => workspace.Rooms)
            .WithOne()
            .HasForeignKey(room => room.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(workspace => workspace.Rooms).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
