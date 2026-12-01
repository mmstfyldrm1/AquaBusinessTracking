using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;

namespace AquaBusinessTrackingWebUI.Models.MachineStop
{
    public class MachineStopDashboardViewModel
    {
        // Özet
        public int TotalStopCount { get; set; }
        public int OngoingStopCount { get; set; }
        public int TotalDowntimeMinutes { get; set; }
        public double AverageDowntimeMinutes { get; set; }
        public int LongestDowntimeMinutes { get; set; }

        // Dağılımlar
        public List<StopGroupItem> ByCategory { get; set; } = new();
        public List<StopGroupItem> TopReasons { get; set; } = new();
        public List<StopGroupItem> ByLocation { get; set; } = new();

        // Detay tablosu
        public List<MachineStopDTO> Stops { get; set; } = new();
    }

    public class StopGroupItem
    {
        public string Name { get; set; } = "-";
        public int Count { get; set; }
        public int TotalMinutes { get; set; }
        public double Percentage { get; set; }
    }
}