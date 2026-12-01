
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EntityLayer.Concrete
{
    public class DB_MachineStopReason : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecId { get; set; }



        [Required]
        [MaxLength(150)]
        public string ReasonName { get; set; }

        [MaxLength(100)]
        public string? ReasonCategory { get; set; }

        public bool IsActive { get; set; } = true;

        [JsonIgnore]
        public virtual ICollection<DB_MachineStop> MachineStops { get; set; } = new List<DB_MachineStop>();

    }
}
