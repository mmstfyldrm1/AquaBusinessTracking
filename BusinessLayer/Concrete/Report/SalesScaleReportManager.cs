using BusinessLayer.Abstract;
using BusinessLayer.Abstract.Reports;
using DTOLayer.Dtos.SalesScale;

namespace BusinessLayer.Concrete.Reports
{
    public class SalesScaleReportManager : ISalesScaleReportService
    {
        private readonly ISalesScaleService _salesScaleService;

        public SalesScaleReportManager(ISalesScaleService salesScaleService)
        {
            _salesScaleService = salesScaleService;
        }

        public async Task<SalesScaleDailyReportDto> GetDailyReportAsync(DateTime reportDate)
        {
            reportDate = reportDate.Date;
            var nextDay = reportDate.AddDays(1);

            var items = await _salesScaleService
                .GetWithSearchDetails(reportDate, nextDay);

            return new SalesScaleDailyReportDto
            {
                ReportDate = reportDate,
                Items = items
                    .Where(x => x.DeleteDate == null)
                    .OrderBy(x => x.ScaleHours.TimeOfDay)
                    .ToList()
            };
        }
    }
}