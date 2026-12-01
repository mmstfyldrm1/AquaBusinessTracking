using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.BoilerSteamFeedWaterCondensateDataDtos;
using DTOLayer.Dtos.ShiftDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{

    public class BoilerSteamFeedWaterCondensateDataController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;

        public BoilerSteamFeedWaterCondensateDataController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCondensateData()
        {
            var client = _httpClientFactory.CreateClient();

            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "BoilerSteamFeedWaterCondensateData/GetCondensateData");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            if (!_currentUserService.HasPermission("KAZAN.BoilerSteamFeedWaterCondensateData.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/BoilerSteamFeedWaterCondensateData/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<BoilerSteamFeedWaterCondensateDataDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<BoilerSteamFeedWaterCondensateDataDto>>(json);
            if (values == null || !values.Any())
                return View(new List<BoilerSteamFeedWaterCondensateDataDto>());
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            await LoadShiftListAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("KAZAN.BoilerSteamFeedWaterCondensateData.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/BoilerSteamFeedWaterCondensateData/getbyid/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetCondensateData");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<BoilerSteamFeedWaterCondensateDataDto>(json);

                var model = new ModalViewModel<BoilerSteamFeedWaterCondensateDataDto>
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
                if (!_currentUserService.HasPermission("KAZAN.BoilerSteamFeedWaterCondensateData.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var model = new ModalViewModel<BoilerSteamFeedWaterCondensateDataDto>
                {
                    Entity = new BoilerSteamFeedWaterCondensateDataDto(),
                    IsEdit = false,
                    ModalTitle = "Kayıt Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<BoilerSteamFeedWaterCondensateDataDto> model)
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
                await client.PutAsync($"{_apiSettings.BaseUrl}/BoilerSteamFeedWaterCondensateData/update/{dto.RecId}", content);
            }
            else
            {
                dto.InsertDate = DateTime.Now;
                await client.PostAsync($"{_apiSettings.BaseUrl}/BoilerSteamFeedWaterCondensateData/add", content);
            }

            return RedirectToAction("GetCondensateData");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("KAZAN.BoilerSteamFeedWaterCondensateData.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/BoilerSteamFeedWaterCondensateData/delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetCondensateData");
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
