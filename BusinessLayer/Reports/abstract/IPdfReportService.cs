using DTOLayer.Dtos.Report.PapperMachineDtos;
using DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos;
using DTOLayer.Dtos.SalesScale;

namespace BusinessLayer.Reports.@abstract
{
    public interface IPdfReportService
    {
        byte[] GenerateTestPdf();

        byte[] GenerateMachineDailyReportPdf(MachineDailyReportDto report);

        byte[] GenerateSalesScaleReportPdf(SalesScaleDailyReportDto report);

        public byte[] GenerateMachinePeriodReportPdf(MachinePeriodReportDto report);
    }
}