namespace AquaBusinessTrackingWebUI.Models.PapperMachineReading
{
    public class GroupSummary
    {
        public string GroupName { get; set; } = string.Empty;
        public int TagCount { get; set; }
        public List<PlcReadingViewDto> Items { get; set; } = new();
    }
}
