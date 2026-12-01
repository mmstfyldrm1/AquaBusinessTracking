using DTOLayer.Dtos.SalesScale;

namespace BusinessLayer.Abstract.Reports
{
    public interface ISalesScaleReportService
    {
        Task<SalesScaleDailyReportDto> GetDailyReportAsync(DateTime reportDate);
    }
}
