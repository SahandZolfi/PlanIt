using Microsoft.EntityFrameworkCore;
using PlanIt.Domain.Entities.TaskEntites;
using PlanIt.Domain.Entities.UserEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PlanIt.Persistence.DataBaseContext
{
    public class PlanItDBContext : DbContext
    {
        public PlanItDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        #region User related tables
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserTempCode> UserTempCodes { get; set; }
        public DbSet<AccountActivity> AccountActivities { get; set; }
        #endregion

        #region Task related tables
        public DbSet<TaskGroup> TaskGroups { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        #endregion
    }
}
