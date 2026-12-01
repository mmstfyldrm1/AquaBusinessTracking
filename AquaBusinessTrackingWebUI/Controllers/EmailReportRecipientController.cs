using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.Email;
using AquaBusinessTrackingWebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AquaBusinessTrackingWebUI.Controllers
{
    public class EmailReportRecipientController : Controller
    {
        private readonly AuthorizedHttpClientService _authorizedHttpClient;
        private readonly IConfiguration _configuration;
        private readonly ApiSettings _apiSettings;

        public EmailReportRecipientController(AuthorizedHttpClientService authorizedHttpClient, IConfiguration configuration, IOptions<ApiSettings> apiSettings)
        {
            _authorizedHttpClient = authorizedHttpClient;
            _configuration = configuration;
            _apiSettings = apiSettings.Value;
        }

        private HttpClient CreateApiClient()
        {
            var client = _authorizedHttpClient.CreateClient();

            var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];

            if (string.IsNullOrWhiteSpace(apiBaseUrl))
                throw new InvalidOperationException(
                    "ApiSettings:BaseUrl yapılandırması bulunamadı.");

            client.BaseAddress = new Uri(
                apiBaseUrl.EndsWith("/") ? apiBaseUrl : apiBaseUrl + "/");

            return client;
        }

        // Alıcıları listele
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateApiClient();

                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/EmailReportRecipient/list");
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        $"API hatası: {(int)response.StatusCode} {response.ReasonPhrase} - {body}";
                    return View(new List<EmailReportRecipientViewModel>());
                }

                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = System.Text.Json.JsonSerializer
                    .Deserialize<List<EmailReportRecipientViewModel>>(body, options);

                return View(result ?? new List<EmailReportRecipientViewModel>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Alıcılar yüklenirken hata: " + ex.Message;
                return View(new List<EmailReportRecipientViewModel>());
            }
        }

        // Yeni alıcı ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CreateEmailReportRecipientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen bilgileri kontrol edin.";
                return RedirectToAction(nameof(Index));
            }

            var emails = model.EmailAddress
                .Split(new[] { ',', ';', '\n', '\r', ' ' },
                       StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.ToLowerInvariant())
                .Distinct()
                .ToList();

            if (emails.Count == 0)
            {
                TempData["Error"] = "Geçerli bir e-posta adresi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var invalid = emails
                .Where(x => !System.Net.Mail.MailAddress.TryCreate(x, out _))
                .ToList();

            if (invalid.Any())
            {
                TempData["Error"] = "Geçersiz adres(ler): " + string.Join(", ", invalid);
                return RedirectToAction(nameof(Index));
            }

            var client = CreateApiClient();
            int added = 0;
            var failed = new List<string>();

            foreach (var email in emails)
            {
                try
                {
                    var response = await client.PostAsJsonAsync(
                        "api/EmailReportRecipient",
                        new CreateEmailReportRecipientViewModel
                        {
                            ReportCode = model.ReportCode,
                            EmailAddress = email,
                            IsActive = model.IsActive ?? true
                        });

                    if (response.IsSuccessStatusCode) added++;
                    else failed.Add(email);
                }
                catch
                {
                    failed.Add(email);
                }
            }

            if (added > 0)
                TempData["Success"] = $"{added} alıcı eklendi.";
            if (failed.Count > 0)
                TempData["Error"] = "Eklenemeyenler: " + string.Join(", ", failed);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
    UpdateEmailReportRecipientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen bilgileri kontrol edin.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var client = CreateApiClient();

                var response = await client.PutAsJsonAsync(
                    "api/EmailReportRecipient",
                    model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "E-posta alıcısı güncellendi.";
                }
                else
                {
                    TempData["Error"] =
                        "Güncelleme başarısız: " +
                        await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Güncelleme sırasında bağlantı hatası oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = CreateApiClient();

                var response = await client.DeleteAsync(
                    $"api/EmailReportRecipient/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "E-posta alıcısı silindi.";
                }
                else
                {
                    TempData["Error"] =
                        "Silme işlemi başarısız: " +
                        await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Silme sırasında bağlantı hatası oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}