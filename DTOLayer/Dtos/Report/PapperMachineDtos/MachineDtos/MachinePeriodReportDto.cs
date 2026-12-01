namespace DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos
{
    public class MachinePeriodReportDto
    {
        public int MachineId { get; set; }
        public string MachineName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<DateTime> Days { get; set; } = new();
        public List<MachinePeriodTagDto> Tags { get; set; } = new();

        public bool HasMissingData => Tags.Any(t => t.MissingDays > 0);
    }
}
