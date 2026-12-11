using Maker_Checker_Impl.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maker_Checker_Impl.Data.Context.Configurations
{
    public class RoleActivityConfiguration:IEntityTypeConfiguration<RoleActivity>
    {
        public void Configure(EntityTypeBuilder<RoleActivity> builder)
        {
            builder.HasKey(ra => new
            {
                ra.RoleId,
                ra.ActivityId
            });

            builder.Property(ra => ra.IsEnabled).HasDefaultValue(false);

            builder.HasOne(ra => ra.Role)
                .WithMany(r => r.RoleActivities)
                .HasForeignKey(r => r.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ra => ra.Activity)
                .WithMany(a => a.RoleActivities)
                .HasForeignKey(ra => ra.ActivityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
