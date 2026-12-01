namespace AquaBusinessTrackingWebUI.Models.PapperMachineReading
{
    public class PapperMachineAnalysisViewModel
    {
        public string? ErrorMessage { get; set; }

        public List<PlcReadingViewDto> Readings { get; set; } = new();
        public List<PlcReadingViewDto> StaleReadings { get; set; } = new();
        public List<GroupSummary> Groups { get; set; } = new();

        public int TotalTagCount { get; set; }
        public DateTime? LastReadingTime { get; set; }
        public bool IsDataFresh { get; set; }

        public PlcReadingViewDto? ConnectedTime { get; set; }
        public PlcReadingViewDto? WoundTonnage { get; set; }
        public double? TonnagePerConnectedUnit { get; set; }
    }
}
