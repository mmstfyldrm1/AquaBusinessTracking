using BusinessLayer.Abstract;
using BusinessLayer.Abstract.Integrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaBusinessTrackingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SentezIntegrationsController : ControllerBase
    {
        private readonly ISentezQueryService _service;
        private readonly IPlcService _plcService;
        private readonly ILogger<SentezIntegrationsController> _logger;


        public SentezIntegrationsController(ISentezQueryService service, IPlcService plcService, ILogger<SentezIntegrationsController> logger)
        {
            _service = service;
            _plcService = plcService;
            _logger = logger;
        }


        [HttpGet("getpreviousdaystock")]
        public async Task<IActionResult> GetPreviousDay()
        {
            _logger.LogInformation(
                "Önceki gün stok bilgileri isteniyor. Kullanıcı={User}",
                User?.Identity?.Name);


            var result = await _service.GetPreviousDayStockAsync();


            _logger.LogInformation(
                "Önceki gün stok bilgileri başarıyla getirildi.");


            return Ok(result);
        }


        [HttpGet("getStock")]
        public async Task<IActionResult> GetStock()
        {
            _logger.LogInformation(
                "Stok bilgileri isteniyor. Kullanıcı={User}",
                User?.Identity?.Name);


            var result = await _service.GetStockAsync();


            _logger.LogInformation(
                "Stok bilgileri başarıyla getirildi.");


            return Ok(result);
        }


        [HttpGet("getpreviousdaySales")]
        public async Task<IActionResult> GetSalesPreviousDay()
        {
            _logger.LogInformation(
                "Önceki gün satış bilgileri isteniyor.");


            var result = await _service.GetPreviousDaySalesAsync();


            _logger.LogInformation(
                "Önceki gün satış bilgileri başarıyla getirildi.");


            return Ok(result);
        }


        [HttpGet("getSales")]
        public async Task<IActionResult> GetSales()
        {
            _logger.LogInformation(
                "Satış bilgileri isteniyor.");


            var result = await _service.GetSalesAsync();


            _logger.LogInformation(
                "Satış bilgileri başarıyla getirildi.");


            return Ok(result);
        }


        [HttpGet("getLas7DaysProductionAsync")]
        public async Task<IActionResult> GetLas7DaysProductionAsync(DateTime? startDate, DateTime? endDate)
        {
            _logger.LogInformation(
                "Son 7 günlük üretim bilgileri isteniyor.");


            var result = await _service.GetLas7DaysProductionAsync(startDate, endDate);


            _logger.LogInformation(
                "Son 7 günlük üretim bilgileri getirildi.");


            return Ok(result);
        }

        [HttpGet("getLas7DaysRawMaterilsAsync")]
        public async Task<IActionResult> GetLas7DaysRawMaterilsAsync(DateTime? startDate, DateTime? endDate)
        {
            _logger.LogInformation(
                "Son 7 günlük Atık Kağıt bilgileri isteniyor.");


            var result = await _service.GetLas7DaysRawMaterilsAsync(startDate, endDate);


            _logger.LogInformation(
                "Son 7 günlük Atık Kağıt bilgileri isteniyor.");


            return Ok(result);
        }

        [HttpGet("getLas7DaysSalesAsync")]
        public async Task<IActionResult> GetLas7DaysSalesAsync(DateTime? startDate, DateTime? endDate)
        {
            _logger.LogInformation(
                "Son 7 günlük satış bilgileri isteniyor.");


            var result = await _service.GetLas7DaysSalesAsync(startDate, endDate);


            _logger.LogInformation(
                "Son 7 günlük satış bilgileri getirildi.");


            return Ok(result);
        }


        [HttpGet("getLas30DaysProductionAsync")]
        public async Task<IActionResult> GetLas30DaysProductionAsync()
        {
            _logger.LogInformation(
                "Son 30 günlük üretim bilgileri isteniyor.");


            var result = await _service.GetLas30DaysProductionAsync();


            _logger.LogInformation(
                "Son 30 günlük üretim bilgileri getirildi.");


            return Ok(result);
        }


        [HttpGet("getRawMaterielsPreviousDayStockAsync")]
        public async Task<IActionResult> GetRawMaterielsPreviousDayStockAsync()
        {
            _logger.LogInformation(
                "Önceki gün hammadde stok bilgileri isteniyor.");


            var result = await _service.GetRawMaterielsPreviousDayStockAsync();


            _logger.LogInformation(
                "Önceki gün hammadde stok bilgileri getirildi.");


            return Ok(result);
        }


        [HttpGet("getRawMaterielsStockAsync")]
        public async Task<IActionResult> GetRawMaterielsStockAsync()
        {
            _logger.LogInformation(
                "Hammadde stok bilgileri isteniyor.");


            var result = await _service.GetRawMaterielsStockAsync();


            _logger.LogInformation(
                "Hammadde stok bilgileri başarıyla getirildi.");


            return Ok(result);
        }


        [HttpGet("updateMachineRandoman/{workhours}/{quantity}")]
        public async Task<IActionResult> UpdateMachineRandoman(double workhours, double quantity)
        {
            _logger.LogInformation(
                "Makine Randoman çalışma saati ve miktarı güncelleniyor. ÇalışmaSaati={WorkHours}, Miktar={Quantity}",
                workhours, quantity);

            var result = await _service.InsertMachineRandoman(workhours, quantity);


            _logger.LogInformation(
                "Makine Randoman güncelleme işlemi tamamlandı.");


            return Ok(result);
        }


        [HttpGet("searchSales")]
        public async Task<IActionResult> GetSalesGetbyDate(DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation(
                "Belirli tarihler arasında satış bilgileri isteniyor. BaşlangıçTarihi={StartDate}, BitişTarihi={EndDate}",
                startDate, endDate);

            var result = await _service.GetSalesGetbyDateAsync(startDate, endDate);

            _logger.LogInformation(
                "Belirli tarihler arasında satış bilgileri getirildi. BaşlangıçTarihi={StartDate}, BitişTarihi={EndDate}",
                startDate, endDate);

            return Ok(result);
        }

        [HttpGet("searchProduction")]
        public async Task<IActionResult> GetProductionGetbyDate(DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation(
                "Belirli tarihler arasında üretim bilgileri isteniyor. BaşlangıçTarihi={StartDate}, BitişTarihi={EndDate}",
                startDate, endDate);
            var result = await _service.GetStockWithByDateRange(startDate, endDate);
            _logger.LogInformation(
                "Belirli tarihler arasında üretim bilgileri getirildi. BaşlangıçTarihi={StartDate}, BitişTarihi={EndDate}",
                startDate, endDate);
            return Ok(result);
        }

        [HttpGet("getStockByInventoryCode")]
        public async Task<IActionResult> GetStockByInventoryCode(string inventoryCode)
        {
            _logger.LogInformation(
                "Belirli bir envanter koduna sahip stok bilgileri isteniyor. EnvanterKodu={InventoryCode}",
                inventoryCode);
            var result = await _service.GetStockByInventoryCode(inventoryCode);
            _logger.LogInformation(
                "Belirli bir envanter koduna sahip stok bilgileri getirildi. EnvanterKodu={InventoryCode}",
                inventoryCode);
            return Ok(result);
        }

        [HttpGet("getStockByInventoryCodeAndWidthCM")]
        public async Task<IActionResult> GetStockByInventoryCodeAndWidthCM(string inventoryCode, double WidthCM)
        {
            _logger.LogInformation(
                "Belirli bir envanter koduna ve genişliğe sahip stok bilgileri isteniyor. EnvanterKodu={InventoryCode}, GenişlikCM={WidthCM}",
                inventoryCode, WidthCM);
            var result = await _service.GetStockByInventoryCodeAndWidthCM(inventoryCode, WidthCM);
            _logger.LogInformation(
                "Belirli bir envanter koduna ve genişliğe sahip stok bilgileri getirildi. EnvanterKodu={InventoryCode}, GenişlikCM={WidthCM}",
                inventoryCode, WidthCM);
            return Ok(result);
        }
    }


}