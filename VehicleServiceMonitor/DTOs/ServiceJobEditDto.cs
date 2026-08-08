using System.ComponentModel.DataAnnotations;

namespace VehicleServiceMonitor.DTOs
{
    public class ServiceJobEditDto
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        [Phone]
        public string ContactNumber { get; set; } = "";

        [Required]
        public string VehicleMake { get; set; } = "";

        [Required]
        public string VehicleModel { get; set; } = "";

        [Range(1950, 2100)]
        public int ModelYear { get; set; }

        [Required]
        public string PlateNumber { get; set; } = "";

        [Required]
        public string VehicleColor { get; set; } = "";

        [Required]
        public string ServiceType { get; set; } = "";

        [Required]
        public string ServiceBay { get; set; } = "";

        [Required]
        public string Status { get; set; } = "Waiting";

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime ExpectedReleaseDate { get; set; }

        public string Remarks { get; set; } = "";
    }
}