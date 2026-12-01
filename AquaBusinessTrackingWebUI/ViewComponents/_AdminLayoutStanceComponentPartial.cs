using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.MachineStop;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AquaBusinessTrackingWebUI.ViewComponents
{
    public class _AdminLayoutStanceComponentPartial : ViewComponent
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        // Tabloda gösterilecek maksimum kayıt
        private const int DetailRowLimit = 50;

        public _AdminLayoutStanceComponentPartial(
            AuthorizedHttpClientService httpClientFactory,
            IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/MachineStop/details");

            if (!response.IsSuccessStatusCode)
                return View(new MachineStopDashboardViewModel());

            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<MachineStopDTO>>(json)
                         ?? new List<MachineStopDTO>();

            // Silinmiş kayıtları dışarıda bırak
            values = values.Where(x => x.DeleteDate == null).ToList();

            return View(BuildModel(values));
        }

        private static MachineStopDashboardViewModel BuildModel(List<MachineStopDTO> values)
        {
            var model = new MachineStopDashboardViewModel();
            if (!values.Any())
                return model;

            // Devam eden duruşlarda süreyi şu ana kadar hesapla
            int Minutes(MachineStopDTO x) => x.EndTime.HasValue
                ? x.DowntimeDuration
                : Math.Max(0, (int)(DateTime.Now - x.StartTime).TotalMinutes);

            var totalMinutes = values.Sum(Minutes);

            model.TotalStopCount = values.Count;
            model.OngoingStopCount = values.Count(x => !x.EndTime.HasValue);
            model.TotalDowntimeMinutes = totalMinutes;
            model.AverageDowntimeMinutes = Math.Round(values.Average(x => (double)Minutes(x)), 1);
            model.LongestDowntimeMinutes = values.Max(Minutes);

            List<StopGroupItem> Group(Func<MachineStopDTO, string?> key, int take) =>
                values
                    .GroupBy(x => string.IsNullOrWhiteSpace(key(x)) ? "Tanımsız" : key(x)!)
                    .Select(g => new StopGroupItem
                    {
                        Name = g.Key,
                        Count = g.Count(),
                        TotalMinutes = g.Sum(Minutes),
                        Percentage = totalMinutes == 0
                            ? 0
                            : Math.Round(g.Sum(Minutes) * 100.0 / totalMinutes, 1)
                    })
                    .OrderByDescending(g => g.TotalMinutes)
                    .Take(take)
                    .ToList();

            model.ByCategory = Group(x => x.ReasonCategory, 6);
            model.TopReasons = Group(x => x.StopReasonName, 5);
            model.ByLocation = Group(x => x.StopPointName, 5);

            model.Stops = values
                .OrderByDescending(x => !x.EndTime.HasValue)   // devam edenler en üstte
                .ThenByDescending(x => x.StartTime)
                .Take(DetailRowLimit)
                .ToList();

            return model;
        }
    }
}