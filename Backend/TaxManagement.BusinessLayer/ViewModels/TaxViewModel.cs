using System.ComponentModel.DataAnnotations;

using TaxManagement.Entities.Enums;

namespace TaxManagement.BusinessLayer.ViewModels
{
    public class TaxViewModel
    {
        public long TaxFormId { get; set; }

        [Required(ErrorMessage = "Form Type is Required.")]
        [EnumDataType(typeof(FormType), ErrorMessage = "Invalid Form Type.")]
        public FormType FormType { get; set; }

        [Required(ErrorMessage = "Filing Date is Required.")]
        public DateTime? FilingDate { get; set; }

        [Required(ErrorMessage = "TotalTaxAmount is Required.")]
        [Range(1000.01, double.MaxValue, ErrorMessage = "TotalTaxAmount must be greater than 1000.")]
        public decimal TotalTaxAmount { get; set; }

        [Required(ErrorMessage = "User ID is Required.")]
        public int? UserId { get; set; }
    }

}


