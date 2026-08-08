using System.ComponentModel.DataAnnotations;

namespace VehicleServiceMonitor.DTOs
{
    public class ServiceJobReleaseDto
    {
        public int Id { get; set; }

        public string ServiceNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string PlateNumber { get; set; } = "";

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Release Date and Time")]
        public DateTime ReleaseDateTime { get; set; } = DateTime.Now;
    }
}