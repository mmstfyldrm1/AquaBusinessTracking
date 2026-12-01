using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccsessLayer.Configurations
{
    public class MachineStopEquipmentConfiguration : IEntityTypeConfiguration<DB_MachineStopEquipment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<DB_MachineStopEquipment> builder)
        {
            builder.HasKey(x => x.RecId);

            builder.Property(x => x.EquipmentName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.HasMany(x => x.MachineStops)
                .WithOne(x => x.StopEquipment)
                .HasForeignKey(x => x.StopEquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
            .HasOne(x => x.Shift)
            .WithMany(x => x.MachineStopEquipment)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.AppUser)
                .WithMany(x => x.MachineStopEquipment)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.Department)
                .WithMany(x => x.MachineStopEquipment)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
