using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccsessLayer.Configurations
{
    public class MachineStopReasonConfiguration
        : IEntityTypeConfiguration<DB_MachineStopReason>
    {
        public void Configure(EntityTypeBuilder<DB_MachineStopReason> builder)
        {
            builder.HasKey(x => x.RecId);

            builder.Property(x => x.ReasonName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.ReasonCategory)
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasMany(x => x.MachineStops)
                .WithOne(x => x.StopReason)
                .HasForeignKey(x => x.StopReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
             .HasOne(x => x.Shift)
             .WithMany(x => x.MachineStopReason)
             .HasForeignKey(x => x.ShiftId)
             .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.AppUser)
                .WithMany(x => x.MachineStopReason)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.Department)
                .WithMany(x => x.MachineStopReason)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}