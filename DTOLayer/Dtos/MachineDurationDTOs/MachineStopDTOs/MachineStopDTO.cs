namespace DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs
{
    public class MachineStopDTO
    {
        public int RecId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int StopPointId { get; set; }

        public string? StopPointName { get; set; }

        public int StopReasonId { get; set; }


        public int StopEquipmentId { get; set; }

        public string? StopReasonName { get; set; }

        public string? StopEquipmentName { get; set; }

        public string? ReasonCategory { get; set; }

        public string? Explanation { get; set; }

        public int? ShiftId { get; set; }

        public int? DepartmentId { get; set; }

        public int? AppUserId { get; set; }

        public ushort EntrySource { get; set; } = 0;

        public int DowntimeDuration
        {
            get
            {
                return EndTime.HasValue
                    ? (int)(EndTime.Value - StartTime).TotalMinutes
                    : 0;
            }
        }

        public DateTime? InsertDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public DateTime? DeleteDate { get; set; }


        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        public string CreatedByName { get; set; }

        public string ShiftName { get; set; }
    }
}
