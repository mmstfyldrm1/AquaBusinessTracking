using DTOLayer.Dtos.SentezProductionDtos;

namespace AquaBusinessTrackingWebUI.Models.AdminDashboard
{
    public class SentezStockViewModel
    {
        public SentezIntegrationsResponsoDto<SentezProductionDto> PreviousDay { get; set; }
        public SentezIntegrationsResponsoDto<SentezProductionDto> Stock { get; set; }
    }
}
