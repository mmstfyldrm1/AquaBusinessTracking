namespace DTOLayer.Dtos.SalesScale
{
    public class SalesScaleDailyReportDto
    {
        public DateTime ReportDate { get; set; }
        public List<SalesScaleDto> Items { get; set; } = new();

        public int TotalCount => Items.Count;
        public decimal TotalDelivery => Items.Sum(x => x.DeliveryQuantity);
        public decimal TotalScale => Items.Sum(x => x.ScaleQuantity);
        public decimal TotalGap => TotalScale - TotalDelivery;

        public List<SalesScaleCustomerSummaryDto> CustomerSummary =>
            Items.GroupBy(x => new { x.CurrentAccountCode, x.CurrentAccountName })
                 .Select(g => new SalesScaleCustomerSummaryDto
                 {
                     CustomerName = g.Key.CurrentAccountName,
                     Count = g.Count(),
                     DeliveryQuantity = g.Sum(x => x.DeliveryQuantity),
                     ScaleQuantity = g.Sum(x => x.ScaleQuantity)
                 })
                 .OrderByDescending(x => x.ScaleQuantity)
                 .ToList();
    }

    public class SalesScaleCustomerSummaryDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal DeliveryQuantity { get; set; }
        public decimal ScaleQuantity { get; set; }
        public decimal Gap => ScaleQuantity - DeliveryQuantity;
    }
}