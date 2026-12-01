using AquaBusinessTrackingWebUI.Models.ApiSettings;
using AquaBusinessTrackingWebUI.Models.UIGenericModal;
using AquaBusinessTrackingWebUI.Services;
using DTOLayer.Dtos.DailyShipmentPlanDtos;
using DTOLayer.Dtos.LogisticsTrackingReportDtos;
using DTOLayer.Dtos.ShiftDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace AquaBusinessTrackingWebUI.Controllers
{

    public class LogisticsTrackingReportController : Controller
    {
        private readonly AuthorizedHttpClientService _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly CurrentUserService _currentUserService;
        private readonly UserFavoriteService _userFavoriteService;
        public LogisticsTrackingReportController(AuthorizedHttpClientService httpClientFactory, IOptions<ApiSettings> apiSettings, CurrentUserService currentUserService, UserFavoriteService userFavoriteService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _currentUserService = currentUserService;
            _userFavoriteService = userFavoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogisticsTrackingReportList()
        {
            if (!_currentUserService.HasPermission("M2KANTAR.LogisticsTrackingReport.View"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            int appUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var value = await _userFavoriteService.GetUserFavorites(appUserId, "LogisticsTrackingReport/GetLogisticsTrackingReportList");
            if (value == 1)
            {
                ViewBag.FavMenu = 1;
            }
            else
            {
                ViewBag.FavMenu = 0;
            }

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}/LogisticsTrackingReport/details");
            if (!response.IsSuccessStatusCode)
                return View(new List<LogisticsTrackingReportDto>());
            var json = await response.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<LogisticsTrackingReportDto>>(json);
            if (values == null || !values.Any())
                return View(new List<LogisticsTrackingReportDto>());
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var client = _httpClientFactory.CreateClient();
            await LoadShiftListAsync();
            ViewBag.AppUserName = User.Identity?.Name;

            var user = HttpContext.User;
            var token = Request.Cookies["AuthToken"];
            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            var responsePlan = await client.GetAsync($"{_apiSettings.BaseUrl}/DailyShipmentPlan/getActivePlan");

            if (!responsePlan.IsSuccessStatusCode)
                return RedirectToAction("GetLogisticsTrackingReportList");

            var jsonPlan = await responsePlan.Content.ReadAsStringAsync();
            var dtoPlan = JsonConvert.DeserializeObject<List<DailyShipmentPlanDto>>(jsonPlan);

            if (dtoPlan == null || !responsePlan.IsSuccessStatusCode)
            {
                var errorMessage = await responsePlan.Content.ReadAsStringAsync();
                return Json("Önce Makine Girişi Yapmanız Gerekmekedir");
            }

            var plans = dtoPlan?.Select(x => new SelectListItem
            {
                Value = x.RecId.ToString(),
                Text = x.ShipmentNo.ToString(),
            }).ToList() ?? new();


            ViewBag.Plans = plans;

            if (id.HasValue)
            {
                if (!_currentUserService.HasPermission("M2KANTAR.LogisticsTrackingReport.Update"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }

                var response = await client.GetAsync($"{_apiSettings.BaseUrl}/LogisticsTrackingReport/getbyid/{id}");
                if (!response.IsSuccessStatusCode)
                    return RedirectToAction("GetLogisticsTrackingReportList");

                var json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<LogisticsTrackingReportDto>(json);

                var model = new ModalViewModel<LogisticsTrackingReportDto>
                {
                    Entity = dto,
                    IsEdit = true,
                    ModalTitle = "Lojistik Takip Raporu Güncelle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
            else
            {
                if (!_currentUserService.HasPermission("M2KANTAR.LogisticsTrackingReport.Add"))
                {
                    return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
                }



                var model = new ModalViewModel<LogisticsTrackingReportDto>
                {
                    Entity = new LogisticsTrackingReportDto(),
                    IsEdit = false,
                    ModalTitle = "Lojistik Takip Raporu Ekle",
                    FormAction = "Edit"
                };
                return PartialView("_Edit", model);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Edit(ModalViewModel<LogisticsTrackingReportDto> model)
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
                var result = await client.PutAsync($"{_apiSettings.BaseUrl}/LogisticsTrackingReport/update/{dto.RecId}", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", result);
                }
                if (model.Entity.Status == "IptalEdildi")
                {
                    var UpdatePlanId = await client.PutAsync($"{_apiSettings.BaseUrl}/DailyShipmentPlan/updateIsActiveStatus/{model.Entity.ShipmentPlanId}", null);
                    if (!UpdatePlanId.IsSuccessStatusCode)
                    {
                        var errorMessage = await UpdatePlanId.Content.ReadAsStringAsync();
                        return PartialView("_Edit", result);
                    }
                }
            }
            else
            {

                dto.InsertDate = DateTime.Now;
                var result = await client.PostAsync($"{_apiSettings.BaseUrl}/LogisticsTrackingReport/add", content);
                if (!result.IsSuccessStatusCode)
                {
                    var errorMessage = await result.Content.ReadAsStringAsync();
                    return PartialView("_Edit", result);
                }

                var UpdatePlanId = await client.PutAsync($"{_apiSettings.BaseUrl}/DailyShipmentPlan/updateIsStatus/{model.Entity.ShipmentPlanId}", null);
                if (!UpdatePlanId.IsSuccessStatusCode)
                {
                    var errorMessage = await UpdatePlanId.Content.ReadAsStringAsync();
                    return PartialView("_Edit", result);
                }

            }

            return RedirectToAction("GetLogisticsTrackingReportList");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_currentUserService.HasPermission("M2KANTAR.LogisticsTrackingReport.Delete"))
            {
                return Json(new { success = false, message = "Bu İşlem için yetkiniz bulunmamaktadır" });
            }
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}/LogisticsTrackingReport/delete/{id}");

            //var UpdatePlanId = await client.PutAsync($"{_apiSettings.BaseUrl}/DailyShipmentPlan/updateIsActiveStatus/{ShipmentPlanId}", null);
            //if (!UpdatePlanId.IsSuccessStatusCode)
            //{
            //    var errorMessage = await UpdatePlanId.Content.ReadAsStringAsync();
            //    return PartialView("_Edit", UpdatePlanId);
            //}


            if (response.IsSuccessStatusCode)
                return Redirect("~/LogisticsTrackingReport/GetLogisticsTrackingReportList");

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
