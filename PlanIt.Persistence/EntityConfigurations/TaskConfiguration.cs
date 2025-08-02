using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlanIt.Domain.Entities.TaskEntites;

namespace PlanIt.Persistence.EntityConfigurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");
        builder.HasKey(x=>x.Id);
        builder.Property(x=>x.isDone).HasDefaultValue(false);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Note).HasMaxLength(250);
        builder.Property(x => x.CreationDateTime).IsRequired();
        builder.HasOne(x=>x.TaskGroup).WithMany(x=>x.TaskItems).HasForeignKey(x=>x.TaskGroupId);
    }
}

public class TaskGroupConfiguration : IEntityTypeConfiguration<TaskGroup>
{
    public void Configure(EntityTypeBuilder<TaskGroup> builder)
    {
        builder.ToTable("TaskGroups");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(40);
        builder.HasOne(x => x.User).WithMany(x => x.TaskGroups).HasForeignKey(x => x.UserId);
    }
}
