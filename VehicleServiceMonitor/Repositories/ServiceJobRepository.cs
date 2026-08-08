using VehicleServiceMonitor.Models;

namespace VehicleServiceMonitor.Repositories
{
    public class ServiceJobRepository
    {
        private static List<ServiceJob> jobs =
            new List<ServiceJob>();

        private static int nextId = 1;

        public List<ServiceJob> GetAll()
        {
            return jobs;
        }

        public ServiceJob? GetById(int id)
        {
            return jobs.FirstOrDefault(j => j.Id == id);
        }

        public void Add(ServiceJob job)
        {
            job.Id = nextId;

            job.ServiceNumber =
                "SVC-" + DateTime.Now.ToString("yyyyMMdd")
                + "-" + nextId.ToString("000");

            nextId++;

            jobs.Add(job);
        }

        public void Update(ServiceJob updatedJob)
        {
            ServiceJob? job = GetById(updatedJob.Id);

            if (job == null)
            {
                return;
            }

            job.CustomerName = updatedJob.CustomerName;
            job.ContactNumber = updatedJob.ContactNumber;
            job.VehicleMake = updatedJob.VehicleMake;
            job.VehicleModel = updatedJob.VehicleModel;
            job.ModelYear = updatedJob.ModelYear;
            job.PlateNumber = updatedJob.PlateNumber;
            job.VehicleColor = updatedJob.VehicleColor;
            job.ServiceType = updatedJob.ServiceType;
            job.ServiceBay = updatedJob.ServiceBay;
            job.ExpectedReleaseDate =
                updatedJob.ExpectedReleaseDate;
            job.Status = updatedJob.Status;
            job.Remarks = updatedJob.Remarks;
        }

        public void Release(int id, DateTime releaseTime)
        {
            ServiceJob? job = GetById(id);

            if (job == null)
            {
                return;
            }

            job.ActualReleaseDateTime = releaseTime;
            job.Status = "Released";
        }

        public List<ServiceJob> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetAll();
            }

            return jobs.Where(j =>
                j.ServiceNumber.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                j.CustomerName.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                j.PlateNumber.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                j.VehicleMake.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                ||
                j.VehicleModel.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}