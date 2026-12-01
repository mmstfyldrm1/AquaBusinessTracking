using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.ElectricDtos.CumulativeElectricityConsumptionDtos;
using DTOLayer.Dtos.ShiftDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{
    public class CumulativeElectricityConsumptionController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;

        public CumulativeElectricityConsumptionController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }


        [HttpGet]
        public async Task<IActionResult> GetCumulativeElectricityConsumptionList()
        {
            if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();

            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "CumulativeElectricityConsumption/GetCumulativeElectricityConsumptionList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<CumulativeElectricityConsumptionDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<CumulativeElectricityConsumptionDto>>(json);
            if (values == null || !values.Any())
                return View(new List<CumulativeElectricityConsumptionDto>());
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var client = _httpClientFactory.CreateClient();
            await LoadShiftListAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            var responseLocationList = await client.GetAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/location");
            var jsonLocation = await responseLocationList.Content.ReadAsStringAsync();
            var dtoLocation = JsonConvert.DeserializeObject<List<CumulativeElectricityConsumptionDto>>(jsonLocation);

            if (dtoLocation == null || !responseLocationList.IsSuccessStatusCode)
            {
                return RedirectToAction("GetCumulativeElectricityConsumptionList");
            }

            var Location = dtoLocation
                .Select(x => new SelectListItem { Value = x.RecId.ToString(), Text = x.LocationName })
                .ToList();

            ViewBag.Location = Location;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }

                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/getbyid/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetCumulativeElectricityConsumptionList");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<CumulativeElectricityConsumptionDto>(json);

                var model = new ModalViewModel<CumulativeElectricityConsumptionDto>
                {
                    Entity = dto,
                    IsEdit = true,
                    ModalTitle = "Kayıt Güncelle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
            else
            {
                if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }

                var bulkDto = new CumulativeElectricityConsumptionBulkDto
                {
                    Rows = dtoLocation.Select(x => new LocationConsumptionRowDto
                    {
                        ElectricMeterLocationId = x.RecId,
                        LocationName = x.LocationName
                    }).ToList()
                };

                var model = new ModalViewModel<CumulativeElectricityConsumptionBulkDto>
                {
                    Entity = bulkDto,
                    IsEdit = false,
                    ModalTitle = "Kayıt Ekle",
                    FormAction = "EditBulk"
                };
                return PartialView("_AddBulk", model);
            }
        }

        [HttpGet]
        public IActionResult GetWithSearchDetails()
        {
            ViewData["Title"] = "Elektrik Tüketim  Arama";
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetWithSearchDetailsJson(DateTime StartDate, DateTime EndDate)
        {
            if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            if (StartDate == default || EndDate == default)
            {
                return Json(new { success = false, message = "Başlangıç ve bitiş tarihleri geçerli olmalıdır." });
            }
            var startDateStr = StartDate.ToString("yyyy-MM-dd");
            var endDateStr = EndDate.ToString("yyyy-MM-dd");
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/search?startDate={startDateStr}&endDate={endDateStr}");
            if (!response.IsSuccessStatusCode)
                return View(new List<CumulativeElectricityConsumptionDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<CumulativeElectricityConsumptionDto>>(json);
            if (values == null || !values.Any())
                return Json(new List<CumulativeElectricityConsumptionDto>());

            return Json(values ?? new List<CumulativeElectricityConsumptionDto>());
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<CumulativeElectricityConsumptionDto> model)
        {

            var dto = model.Entity;
            var client = _httpClientFactory.CreateClient();
            dto.DepartmentId = int.Parse(User.FindFirst("DepartmentId")?.Value);
            dto.AppUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            if (model.Entity.RecId != null && model.Entity.RecId > 0)
            {

                var result = await client.PutAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/update/{dto.RecId}", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", model);
                }
            }
            else
            {

                var result = await client.PostAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/add", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", model);
                }
            }

            return RedirectToAction("GetCumulativeElectricityConsumptionList");
        }

        [HttpPost]
        public async Task<IActionResult> EditBulk(ModalViewModel<CumulativeElectricityConsumptionBulkDto> model)
        {
            if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.Add"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }

            var client = _httpClientFactory.CreateClient();
            var departmentId = int.Parse(User.FindFirst("DepartmentId")?.Value);
            var appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var bulk = model.Entity;
            var rowsToSave = bulk.Rows.Where(r => r.Consumption.HasValue);

            foreach (var row in rowsToSave)
            {
                var dto = new CumulativeElectricityConsumptionDto
                {
                    ReceiptDate = (DateTime)bulk.ReceiptDate,
                    Year = bulk.Year,
                    Month = bulk.Month,
                    ShiftId = bulk.ShiftId,
                    ElectricMeterLocationId = row.ElectricMeterLocationId,
                    Consumption = row.Consumption.Value,
                    InductiveReactive = (float)row.InductiveReactive,
                    CapacitiveReactive = (float)row.CapacitiveReactive,
                    DepartmentId = departmentId,
                    AppUserId = appUserId
                };

                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var result = await client.PostAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/add", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                    // loglayabilirsin, döngüye devam ediyoruz
                }
            }

            return RedirectToAction("GetCumulativeElectricityConsumptionList");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("ELEKTRIK.CumulativeElectricityConsumption.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/CumulativeElectricityConsumption/delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetCumulativeElectricityConsumptionList");
            }
            else
            {
                return Json(new { success = false, message = "Silme işlemi başarısız oldu." });
            }


        }

        private async Task LoadShiftListAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var sb = new StringBuilder();
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/Shift/getall");


            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ShiftDto>>(jsonData);
                if (values != null)
                {
                    ViewBag.Shifts = values.Select(r => new SelectListItem
                    {
                        Value = r.RecId.ToString(),
                        Text = r.ShiftName.ToString()
                    }).ToList();
                }
            }
        }
    }

}
