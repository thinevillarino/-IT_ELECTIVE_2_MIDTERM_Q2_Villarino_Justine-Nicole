namespace VehicleServiceMonitor.Models
{
    public class ServiceJob
    {
        public int Id { get; set; }

        public string ServiceNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string ContactNumber { get; set; } = "";

        public string VehicleMake { get; set; } = "";

        public string VehicleModel { get; set; } = "";

        public int ModelYear { get; set; }

        public string PlateNumber { get; set; } = "";

        public string VehicleColor { get; set; } = "";

        public string ServiceType { get; set; } = "";

        public string ServiceBay { get; set; } = "";

        public DateTime CheckInDateTime { get; set; }

        public DateTime ExpectedReleaseDate { get; set; }

        public DateTime? ActualReleaseDateTime { get; set; }

        public string Status { get; set; } = "Waiting";

        public string Remarks { get; set; } = "";
    }
}