using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopDTOs;
using DTOLayer.Dtos.MachineDurationDTOs.MachineStopEquipmentDTOs;
using DTOLayer.Dtos.MachineStopDTOs.MachineStopReasonDTO;
using DTOLayer.Dtos.ShiftDtos;
using DTOLayer.DTOs.MachineStopDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{
    public class MachineStopController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;

        public MachineStopController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMachineStopList()
        {
            if (!_currentUserService.HasPermission("YASKISIM.MachineStop.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "MachineStop/GetMachineStopList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/MachineStop/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<MachineStopDTO>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<MachineStopDTO>>(json);
            if (values == null || !values.Any())
                return View(new List<MachineStopDTO>());

            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            await LoadShiftListAsync();
            await LoadMachineStopListsAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("YASKISIM.MachineStop.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/MachineStop/getbyId/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetMachineStopList");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<MachineStopDTO>(json);

                var model = new ModalViewModel<MachineStopDTO>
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
                if (!_currentUserService.HasPermission("YASKISIM.MachineStop.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }
                var model = new ModalViewModel<MachineStopDTO>
                {
                    Entity = new MachineStopDTO(),
                    IsEdit = false,
                    ModalTitle = "Kayıt Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<MachineStopDTO> model)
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
                var result = await client.PutAsync($"{_apiSettings.BaseUrl}/MachineStop/update/{dto.RecId}", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", model);
                }
            }
            else
            {
                dto.InsertDate = DateTime.Now;
                var result = await client.PostAsync($"{_apiSettings.BaseUrl}/MachineStop/add", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", model);
                }
            }

            return RedirectToAction("GetMachineStopList");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("YASKISIM.MachineStop.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/MachineStop/delete/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction("GetMachineStopList");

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

        private async Task LoadMachineStopListsAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var pointsTask = GetListAsync<MachineStopPointDTO>(client, "MachineStopPoint/getall");
            var reasonsTask = GetListAsync<MachineStopReasonDTO>(client, "MachineStopReason/getall");
            var equipmentsTask = GetListAsync<MachineStopEquipmentDto>(client, "MachineStopEquipment/getall");

            await Task.WhenAll(pointsTask, reasonsTask, equipmentsTask);

            ViewBag.StopPoints = pointsTask.Result
                .Where(x => x.IsActive)
                .Select(x => new SelectListItem
                {
                    Value = x.RecId.ToString(),
                    Text = x.PointName ?? "-"
                }).ToList();

            ViewBag.StopReasons = reasonsTask.Result
                .Where(x => x.IsActive)
                .Select(x => new SelectListItem
                {
                    Value = x.RecId.ToString(),
                    Text = string.IsNullOrWhiteSpace(x.ReasonCategory)
                        ? x.ReasonName ?? "-"
                        : $"{x.ReasonName} ({x.ReasonCategory})"
                }).ToList();

            ViewBag.StopEquipments = equipmentsTask.Result
                .Where(x => x.IsActive)
                .Select(x => new SelectListItem
                {
                    Value = x.RecId.ToString(),
                    Text = x.EquipmentName ?? "-"
                }).ToList();
        }

        // Hata olursa boş liste döner, sayfa yine açılır
        private async Task<List<T>> GetListAsync<T>(HttpClient client, string endpoint)
        {
            try
            {
                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/{endpoint}");

                if (!response.IsSuccessStatusCode)
                    return new List<T>();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }
    }
}
