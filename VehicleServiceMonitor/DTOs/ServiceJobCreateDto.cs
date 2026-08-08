using System.ComponentModel.DataAnnotations;

namespace VehicleServiceMonitor.DTOs
{
    public class ServiceJobCreateDto
    {
        [Required]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } = "";

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = "";

        [Required]
        [Display(Name = "Vehicle Make")]
        public string VehicleMake { get; set; } = "";

        [Required]
        [Display(Name = "Vehicle Model")]
        public string VehicleModel { get; set; } = "";

        [Required]
        [Range(1950, 2100)]
        [Display(Name = "Model Year")]
        public int ModelYear { get; set; }

        [Required]
        [Display(Name = "Plate Number")]
        public string PlateNumber { get; set; } = "";

        [Required]
        [Display(Name = "Vehicle Color")]
        public string VehicleColor { get; set; } = "";

        [Required]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; } = "";

        [Required]
        [Display(Name = "Service Bay")]
        public string ServiceBay { get; set; } = "";

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Expected Release")]
        public DateTime ExpectedReleaseDate { get; set; }

        [StringLength(300)]
        public string Remarks { get; set; } = "";
    }
}