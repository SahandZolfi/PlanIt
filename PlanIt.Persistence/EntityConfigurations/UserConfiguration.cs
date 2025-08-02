using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlanIt.Common.Enums;
using PlanIt.Domain.Entities.UserEntities;

namespace PlanIt.Persistence.EntityConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Username).IsRequired().HasMaxLength(15);
            builder.Property(x => x.EmailAddress).IsRequired().HasMaxLength(320);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(40);
            builder.Property(x => x.PasswordHash).IsRequired();
            builder.Property(x=>x.IsEmailVerified).IsRequired().HasDefaultValue(false);
            builder.Property(x=>x.RegisterDateTime).IsRequired();
            builder.Property(x => x.RoleId).IsRequired().HasDefaultValue(1);
            builder.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId);
        }
    }

    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(15);
            builder.HasData([
                new Role(){ Id=1,Title="Normal User" },
                new Role(){ Id=2,Title="Admin" }
                ]);
        }
    }

    public class UserTempCodeConfiguration : IEntityTypeConfiguration<UserTempCode>
    {
        public void Configure(EntityTypeBuilder<UserTempCode> builder)
        {
            builder.ToTable("UserTempCodes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x=>x.CodeHash).IsRequired();
            builder.Property(x=>x.TempCodeType).IsRequired().HasDefaultValue(TempCodeType.EmailActivation);
            builder.Property(x => x.CreationDateTime).IsRequired();
            builder.Property(x => x.ExpireDateTime).IsRequired();
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        }
    }

    public class AccountActivityConfiguration : IEntityTypeConfiguration<AccountActivity>
    {
        public void Configure(EntityTypeBuilder<AccountActivity> builder)
        {
            builder.ToTable("AccountActivities");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.AccountActivityType).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(320);
            builder.Property(x => x.CreationDateTime).IsRequired();
            builder.HasOne(x=>x.User).WithMany(x=>x.AccountActivities).HasForeignKey(x=>x.UserId);
        }
    }
}
