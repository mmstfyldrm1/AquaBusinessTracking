using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.KazanDtos.KazanHeadDtos;
using DTOLayer.Dtos.SentezIntegrationsDtos;
using DTOLayer.Dtos.SentezProductionDtos;
using DTOLayer.Dtos.ShiftDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{

    public class KazanChemicalsController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;

        public KazanChemicalsController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        public async Task<IActionResult> GetKazanChemicalsList()
        {
            if (!_currentUserService.HasPermission("KAZAN.KazanChemicals.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "KazanChemicals/GetKazanChemicalsList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/KazanChemicals/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<KazanChemicalsHeadDto>());

            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<KazanChemicalsHeadDto>>(json);
            if (values == null || !values.Any())
                return View(new List<KazanChemicalsHeadDto>());
            return View(values);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseInventory = await client.GetAsync($"{_apiSettings.BaseUrl}/KazanChemicals/getChemicalInventory");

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

                var headingResponse = await client.GetAsync($"{_apiSettings.BaseUrl}/KazanChemicals/{id}");
                var headingJson = await headingResponse.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<KazanChemicalsHeadDto>(headingJson);

                var model = new ModalViewModel<KazanChemicalsHeadDto>
                {
                    Entity = dto,
                    IsEdit = true,
                    ModalTitle = "Kazan Kimyasal Analizi Güncelle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
            else
            {
                var model = new ModalViewModel<KazanChemicalsHeadDto>
                {
                    IsEdit = false,
                    ModalTitle = "Kazan Kimyasal Analizi Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<KazanChemicalsHeadDto> model)
        {
            var dto = model.Entity;
            dto.DepartmentId = int.Parse(User.FindFirst("DepartmentId")?.Value);
            dto.AppUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var client = _httpClientFactory.CreateClient();
            if (dto.RecId > 0)
            {
                if (!_currentUserService.HasPermission("KAZAN.KazanChemicals.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                dto.UpdateDate = DateTime.Now;
                dto.UpdatedBy = dto.AppUserId;
                var headingContent = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
                var headingResult = await client.PutAsync($"{_apiSettings.BaseUrl}/KazanChemicals", headingContent);
                if (!headingResult.IsSuccessStatusCode)
                {
                    var error = await headingResult.Content.ReadAsStringAsync();
                    Console.WriteLine(error);
                    return PartialView("_Edit", model);
                }

            }
            else
            {
                if (!_currentUserService.HasPermission("KAZAN.KazanChemicals.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                dto.InsertDate = DateTime.Now;
                var headingContent = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
                var headingResponse = await client.PostAsync($"{_apiSettings.BaseUrl}/KazanChemicals", headingContent);
                if (!headingResponse.IsSuccessStatusCode)
                {
                    var error = await headingResponse.Content.ReadAsStringAsync();
                    return PartialView("_Edit", model);
                }

            }
            return RedirectToAction("GetKazanChemicalsList");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("KAZAN.KazanChemicals.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();

            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/KazanChemicals/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction("GetKazanChemicalsList");

            return Json(new { success = false, message = "Silme işlemi başarısız oldu." });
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
