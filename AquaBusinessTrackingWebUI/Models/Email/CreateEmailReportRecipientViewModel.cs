using System.ComponentModel.DataAnnotations;

namespace AquaBusinessTrackingWebUI.Models.Email
{
    public class CreateEmailReportRecipientViewModel
    {

        [Required(ErrorMessage = "Rapor kodu zorunludur.")]
        [StringLength(100)]
        public string ReportCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "En az bir e-posta adresi giriniz.")]
        [StringLength(5000)]
        public string EmailAddress { get; set; } = string.Empty;

        public bool? IsActive { get; set; }

    }
}
