
using BusinessLayer.Abstract.Reports;
using DataAccsessLayer.Concrete.UoW;
using DTOLayer.Dtos.Report.PapperMachineDtos;
using DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete.Reports
{
    public class MachineDailyReportManager : IMachineDailyReportService
    {
        private const int MachineId = 6;
        // Toplamı anlamsız olan değerler (sadece ortalama/min/max gösterilir)
        private static readonly HashSet<string> NonSummableUnits = new(StringComparer.OrdinalIgnoreCase) { "g", "mm" };
        private static readonly HashSet<string> NonSummableTags = new(StringComparer.OrdinalIgnoreCase) { "WINC_R10" }; // Ton Başına Elektrik


        private readonly IUnitOfWork _unitOfWork;

        public MachineDailyReportManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MachineDailyReportDto?> GetDailyReportAsync(DateTime reportDate)
        {
            reportDate = reportDate.Date;

            var closingStart = reportDate.AddDays(1);
            var closingEnd = closingStart.AddHours(1);

            var machine = await _unitOfWork
                .Repository<DB_PlcMachine>()
                .TGetById(MachineId);

            if (machine == null)
                return null;

            var tags = await _unitOfWork
                .Repository<DB_PlcTags>()
                .TGetAll(x =>
                    x.MachineId == MachineId &&
                    x.IsActive);

            var tagIds = tags.Select(x => x.RecId).ToList();

            var readings = await _unitOfWork
                .Repository<DB_PlcReading>()
                .TGetAll(x =>
                    tagIds.Contains(x.PlcTagId) &&
                    x.ReadingTime >= closingStart &&
                    x.ReadingTime < closingEnd);

            var firstReadings = readings
                .GroupBy(x => x.PlcTagId)
                .ToDictionary(
                    x => x.Key,
                    x => x.OrderBy(r => r.ReadingTime).First()
                );

            var report = new MachineDailyReportDto
            {
                MachineId = machine.RecId,
                MachineName = machine.Name,
                ReportDate = reportDate
            };

            foreach (var tag in tags)
            {
                firstReadings.TryGetValue(tag.RecId, out var reading);

                report.Items.Add(new MachineDailyReportItemDto
                {
                    TagId = tag.RecId,
                    TagName = tag.TagName,
                    DisplayName = tag.DisplayName,
                    Unit = tag.Unit,
                    Value = reading?.Value,
                    ReadingTime = reading?.ReadingTime
                });
            }

            return report;
        }

        /// <param name="endDate">Raporun son günü. Boş bırakılırsa dün (bugünün kapanışı henüz yok).</param>
        /// <param name="dayCount">Kaç günlük rapor (varsayılan 30).</param>
        public async Task<MachinePeriodReportDto?> GetPeriodReportAsync(DateTime? endDate = null, int dayCount = 30)
        {
            var end = (endDate ?? DateTime.Today.AddDays(-1)).Date;
            var start = end.AddDays(-(dayCount - 1));

            // D gününün kapanışı = D+1 günü 00:00–01:00 arası ilk okuma
            var windowStart = start.AddDays(1);
            var windowEnd = end.AddDays(1).AddHours(1);

            var machine = await _unitOfWork
                .Repository<DB_PlcMachine>()
                .TGetById(MachineId);

            if (machine == null)
                return null;

            var tags = await _unitOfWork
                .Repository<DB_PlcTags>()
                .TGetAll(x =>
                    x.MachineId == MachineId &&
                    x.IsActive);

            var tagIds = tags.Select(x => x.RecId).ToList();

            // Tek sorgu: 30 günün sadece 00:00–01:00 pencerelerindeki okumaları
            var readings = await _unitOfWork
                .Repository<DB_PlcReading>()
                .TGetAll(x =>
                    tagIds.Contains(x.PlcTagId) &&
                    x.ReadingTime >= windowStart &&
                    x.ReadingTime < windowEnd &&
                    x.ReadingTime.Hour == 0);

            // (Tag, Gün) -> o günün kapanış okuması
            var closing = readings
                .GroupBy(x => (x.PlcTagId, Day: x.ReadingTime.Date.AddDays(-1)))
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(r => r.ReadingTime).First());

            var days = Enumerable.Range(0, dayCount)
                .Select(i => start.AddDays(i))
                .ToList();

            var report = new MachinePeriodReportDto
            {
                MachineId = machine.RecId,
                MachineName = machine.Name,
                StartDate = start,
                EndDate = end,
                Days = days
            };

            foreach (var tag in tags.OrderBy(t => t.RecId))
            {
                var unit = tag.Unit?.Trim();

                var item = new MachinePeriodTagDto
                {
                    TagId = tag.RecId,
                    TagName = tag.TagName,
                    DisplayName = tag.DisplayName?.Trim() ?? tag.TagName,
                    Unit = unit,
                    IsChemical = string.Equals(unit, "lt", StringComparison.OrdinalIgnoreCase),
                    IsSummable = !NonSummableUnits.Contains(unit ?? "") &&
                                 !NonSummableTags.Contains(tag.TagName)
                };

                foreach (var day in days)
                {
                    item.DailyValues[day] =
                        closing.TryGetValue((tag.RecId, day), out var r)
                            ? Convert.ToDouble(r.Value)
                            : null;
                }

                var values = item.DailyValues.Values
                    .Where(v => v.HasValue)
                    .Select(v => v!.Value)
                    .ToList();

                item.MissingDays = dayCount - values.Count;

                if (values.Any())
                {
                    item.Total = item.IsSummable ? values.Sum() : null;
                    item.Average = values.Average();
                    item.Min = values.Min();
                    item.Max = values.Max();
                }

                report.Tags.Add(item);
            }

            return report;
        }
    }
}
