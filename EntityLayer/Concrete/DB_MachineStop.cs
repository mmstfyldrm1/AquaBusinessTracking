
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EntityLayer.Concrete
{
    public class DB_MachineStop : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int MachineId { get; set; }

        public int StopPointId { get; set; }

        public int StopReasonId { get; set; }

        public int StopEquipmentId { get; set; }

        public string? Explanation { get; set; }

        // MANUAL / PLC
        public UInt16 EntrySource { get; set; } = 0;

        [JsonIgnore]
        public virtual DB_MachineStopPoint StopPoint { get; set; }

        [JsonIgnore]
        public virtual DB_MachineStopReason StopReason { get; set; }

        [JsonIgnore]
        public virtual DB_MachineStopEquipment StopEquipment { get; set; }
    }
}
