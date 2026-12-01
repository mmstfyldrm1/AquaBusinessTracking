using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.SentezIntegrationsDtos;
using DTOLayer.Dtos.SentezProductionDtos;
using DTOLayer.Dtos.ShiftDtos;
using DTOLayer.Dtos.WaterPreparationAndConsumptionDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{

    public class WaterPreparationAndConsumptionController : Controller
    {

        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;

        public WaterPreparationAndConsumptionController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetWaterPreparationAndConsumptionList()
        {
            if (!_currentUserService.HasPermission("KIMYASAL.WaterPreparationAndConsumption.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "WaterPreparationAndConsumption/GetWaterPreparationAndConsumptionList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<WaterPreparationAndConsumptionDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<WaterPreparationAndConsumptionDto>>(json);
            if (values == null || !values.Any())
                return View(new List<WaterPreparationAndConsumptionDto>());
            return View(values);

        }

        [HttpGet]
        public IActionResult GetWithSearchDetails()
        {
            ViewData["Title"] = "Su Hazırlama ve Tüketim  Kimyasal Arama";
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetWithSearchDetailsJson(DateTime StartDate, DateTime EndDate)
        {
            if (!_currentUserService.HasPermission("KIMYASAL.WaterPreparationAndConsumption.View"))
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
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/search?startDate={startDateStr}&endDate={endDateStr}");
            if (!response.IsSuccessStatusCode)
                return View(new List<WaterPreparationAndConsumptionDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<WaterPreparationAndConsumptionDto>>(json);
            if (values == null || !values.Any())
                return Json(new List<WaterPreparationAndConsumptionDto>());

            return Json(values ?? new List<WaterPreparationAndConsumptionDto>());
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var client = _httpClientFactory.CreateClient();

            var responseInventory = await client.GetAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/getChemicalInventory");
            if (!responseInventory.IsSuccessStatusCode)
                return RedirectToAction("GetWaterPreparationAndConsumptionList");

            var jsonInventory = await responseInventory.Content.ReadAsStringAsync();
            var dtoInventory = JsonConvert.DeserializeObject<SentezIntegrationsResponsoDto<SentezInventoryResponseDto>>(jsonInventory);

            ViewBag.InventoryList = dtoInventory.Data
              .Select(x => new SelectListItem
              {

                  Value = x.Code,
                  Text = x.Name
              })
              .ToList();

            await LoadShiftListAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("KIMYASAL.WaterPreparationAndConsumption.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }

                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/getbyid/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetWaterPreparationAndConsumptionList");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<WaterPreparationAndConsumptionDto>(json);

                var model = new ModalViewModel<WaterPreparationAndConsumptionDto>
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
                if (!_currentUserService.HasPermission("KIMYASAL.WaterPreparationAndConsumption.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var model = new ModalViewModel<WaterPreparationAndConsumptionDto>
                {
                    Entity = new WaterPreparationAndConsumptionDto(),
                    IsEdit = false,
                    ModalTitle = "Kayıt Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<WaterPreparationAndConsumptionDto> model)
        {
            var dto = model.Entity;
            dto.DepartmentId = int.Parse(User.FindFirst("DepartmentId")?.Value);
            dto.AppUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            if (model.Entity.RecId != null && model.Entity.RecId > 0)
            {
                dto.UpdateDate = DateTime.Now;
                await client.PutAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/update/{dto.RecId}", content);
            }
            else
            {
                dto.InsertDate = DateTime.Now;
                await client.PostAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/add", content);
            }

            return RedirectToAction("GetWaterPreparationAndConsumptionList");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("KIMYASAL.WaterPreparationAndConsumption.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/WaterPreparationAndConsumption/delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetWaterPreparationAndConsumptionList");
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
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
