namespace DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos
{
    public class MachinePeriodTagDto
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string? Unit { get; set; }

        public bool IsChemical { get; set; }
        public bool IsSummable { get; set; }   // Gramaj, çap, ton başına elektrik gibi değerler toplanmaz

        // Gün -> kapanış değeri (yoksa null)
        public Dictionary<DateTime, double?> DailyValues { get; set; } = new();

        public double? Total { get; set; }
        public double? Average { get; set; }
        public double? Min { get; set; }
        public double? Max { get; set; }
        public int MissingDays { get; set; }
    }
}
