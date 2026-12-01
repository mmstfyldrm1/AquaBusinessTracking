using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccsessLayer.Configurations
{
    public class MachineStopPointConfiguration
        : IEntityTypeConfiguration<DB_MachineStopPoint>
    {
        public void Configure(EntityTypeBuilder<DB_MachineStopPoint> builder)
        {
            builder.HasKey(x => x.RecId);

            builder.Property(x => x.PointName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasMany(x => x.MachineStops)
                .WithOne(x => x.StopPoint)
                .HasForeignKey(x => x.StopPointId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
            .HasOne(x => x.Shift)
            .WithMany(x => x.MachineStopPoint)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.AppUser)
                .WithMany(x => x.MachineStopPoint)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.Department)
                .WithMany(x => x.MachineStopPoint)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}