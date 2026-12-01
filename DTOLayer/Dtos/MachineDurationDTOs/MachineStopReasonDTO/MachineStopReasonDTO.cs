namespace DTOLayer.Dtos.MachineStopDTOs.MachineStopReasonDTO
{
    public class MachineStopReasonDTO
    {

        public int RecId { get; set; }

        public string ReasonName { get; set; }

        public string? ReasonCategory { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? InsertDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public DateTime? DeleteDate { get; set; }


        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        public string CreatedByName { get; set; }

        public string ShiftName { get; set; }

        public int? DepartmentId { get; set; }

        public int? AppUserId { get; set; }
        public int? ShiftId { get; set; }
    }
}
