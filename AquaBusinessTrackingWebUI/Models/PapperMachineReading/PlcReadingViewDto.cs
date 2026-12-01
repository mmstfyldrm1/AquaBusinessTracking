namespace AquaBusinessTrackingWebUI.Models.PapperMachineReading
{
    public class PlcReadingViewDto
    {
        public string DisplayName { get; set; } = string.Empty;
        public string? Group { get; set; }
        public string? Unit { get; set; }
        public double Value { get; set; }
        public DateTime ReadingTime { get; set; }
    }
}
