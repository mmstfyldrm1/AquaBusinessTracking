using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.PapperMachineReading;
using AquaBusinessTrackingWebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AquaBusinessTrackingWebUI.Controllers
{
    public class PapperMachineAnalysisController : Controller
    {
        private const int MachineId = 6;
        private static readonly TimeSpan StaleThreshold = TimeSpan.FromMinutes(10);

        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;
        private readonly ILogger<PapperMachineAnalysisController> _logger;

        public PapperMachineAnalysisController(
            AuthorizedHttpClientService httpClientFactory,
            IOptions<ApiSettings> apiSettings,
            CurrentUserService currentUserService,
            UserFavoriteService userFavoriteService,
            ILogger<PapperMachineAnalysisController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetPapperMachineAnalysisList()
        {
            var model = new PapperMachineAnalysisViewModel();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/Plc/readings/{MachineId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Okuma servisi hata döndü: {Status}", response.StatusCode);
                    model.ErrorMessage = "Makine verileri alınamadı.";
                    return View(model);
                }

                var json = await response.Content.ReadAsStringAsync();
                var readings = JsonConvert.DeserializeObject<List<PlcReadingViewDto>>(json);

                if (readings == null || readings.Count == 0)
                {
                    model.ErrorMessage = "Bu makine için okuma bulunamadı.";
                    return View(model);
                }

                model = BuildAnalysis(readings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Makine analizi hazırlanırken hata oluştu");
                model.ErrorMessage = "Analiz hazırlanırken bir hata oluştu.";
            }

            return View(model);
        }

        // ---------------- Analiz ----------------

        private static PapperMachineAnalysisViewModel BuildAnalysis(List<PlcReadingViewDto> readings)
        {
            var now = DateTime.Now;

            var model = new PapperMachineAnalysisViewModel
            {
                Readings = readings,
                LastReadingTime = readings.Max(r => r.ReadingTime),
                TotalTagCount = readings.Count
            };

            // Bayat (güncel olmayan) okumalar
            model.StaleReadings = readings
                .Where(r => now - r.ReadingTime > StaleThreshold)
                .OrderBy(r => r.ReadingTime)
                .ToList();

            model.IsDataFresh = model.StaleReadings.Count == 0;

            // Gruplara göre özet
            model.Groups = readings
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Group) ? "Diğer" : r.Group)
                .Select(g => new GroupSummary
                {
                    GroupName = g.Key,
                    TagCount = g.Count(),
                    Items = g.OrderBy(x => x.DisplayName).ToList()
                })
                .OrderBy(g => g.GroupName)
                .ToList();

            // Ana göstergeler
            var connectedTime = readings.FirstOrDefault(r => r.DisplayName == "Bağlı Süre");
            var wound = readings.FirstOrDefault(r => r.DisplayName == "Sarılan Tonaj");

            model.ConnectedTime = connectedTime;
            model.WoundTonnage = wound;

            // Türetilmiş değer: Bağlı süre başına sarılan tonaj.
            // NOT: "Bağlı Süre" biriminin (dk / saat) doğrulanması gerekir.
            if (connectedTime != null && wound != null && connectedTime.Value > 0)
            {
                model.TonnagePerConnectedUnit = Math.Round(wound.Value / connectedTime.Value, 3);
            }

            return model;
        }
    }






}