using DTOLayer.Dtos.Report.PapperMachineDtos;
using DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos;

namespace BusinessLayer.Abstract.Reports
{
    public interface IMachineDailyReportService
    {
        Task<MachineDailyReportDto?> GetDailyReportAsync(DateTime reportDate);

        Task<MachinePeriodReportDto?> GetPeriodReportAsync(DateTime? endDate = null, int dayCount = 30);


    }
}
