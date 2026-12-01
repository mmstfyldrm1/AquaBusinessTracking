using System.ComponentModel.DataAnnotations;

namespace DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs
{
    public class UpdateMachineStopDTO
    {
        [Required]
        public int RecId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        [Required]
        public int StopPointId { get; set; }

        [Required]
        public int StopReasonId { get; set; }

        [Required]
        public int StopEquipmentId { get; set; }



        [MaxLength(1000)]
        public string? Explanation { get; set; }

        public int DepartmentId { get; set; }

        public DateTime? InsertDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public DateTime? DeleteDate { get; set; }

        public int AppUserId { get; set; }

        public int ShiftId { get; set; }

        public DateTime ReceiptDate { get; set; } = DateTime.Now;
    }
}
