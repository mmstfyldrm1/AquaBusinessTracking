using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.RawMaterialIntakesDtos;
using DTOLayer.Dtos.ShiftDtos;
using DTOLayer.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{
    public class RawMaterialsController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;
        public RawMaterialsController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRawMaterialsList()
        {
            if (!_currentUserService.HasPermission("KAGITKANTAR.RawMaterials.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "RawMaterials/GetRawMaterialsList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<RawMaterialIntakesDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<RawMaterialIntakesDto>>(json);
            if (values == null || !values.Any())
                return View(new List<RawMaterialIntakesDto>());
            return View(values);
        }

        [HttpGet]
        public IActionResult GetWithSearchDetails()
        {
            ViewData["Title"] = "Kantar Satış Arama";
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetWithSearchDetailsJson(DateTime StartDate, DateTime EndDate)
        {
            if (!_currentUserService.HasPermission("KAGITKANTAR.RawMaterials.View"))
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
            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/search?startDate={startDateStr}&endDate={endDateStr}");
            if (!response.IsSuccessStatusCode)
                return View(new List<RawMaterialIntakesDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<RawMaterialIntakesDto>>(json);
            if (values == null || !values.Any())
                return Json(new List<RawMaterialIntakesDto>());

            return Json(values ?? new List<RawMaterialIntakesDto>());
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            await LoadUserListAsync();
            await LoadShiftListAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("KAGITKANTAR.RawMaterials.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/getbyid/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetRawMaterialsList");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<RawMaterialIntakesDto>(json);

                var model = new ModalViewModel<RawMaterialIntakesDto>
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
                if (!_currentUserService.HasPermission("KAGITKANTAR.RawMaterials.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var model = new ModalViewModel<RawMaterialIntakesDto>
                {
                    Entity = new RawMaterialIntakesDto(),
                    IsEdit = false,
                    ModalTitle = "Kayıt Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<RawMaterialIntakesDto> model)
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
                var result = await client.PutAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/update/{dto.RecId}", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                }
            }
            else
            {
                dto.InsertDate = DateTime.Now;
                var result = await client.PostAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/add", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                }

            }

            return RedirectToAction("GetRawMaterialsList");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("KAGITKANTAR.RawMaterials.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/RawMaterialIntake/delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetRawMaterialsList");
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

        private async Task LoadUserListAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/Auth/GetAllUsers");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();

                var users = JsonConvert.DeserializeObject<List<GetListUserDto>>(jsonData);

                ViewBag.Users = users.Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.UserName
                }).ToList();
            }
        }
    }
}
