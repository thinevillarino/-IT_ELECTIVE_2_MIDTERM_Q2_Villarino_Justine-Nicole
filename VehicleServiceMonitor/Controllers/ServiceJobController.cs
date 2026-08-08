using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleServiceMonitor.DTOs;
using VehicleServiceMonitor.Models;
using VehicleServiceMonitor.Repositories;

namespace VehicleServiceMonitor.Controllers
{
    [Authorize]
    public class ServiceJobController : Controller
    {
        private readonly ServiceJobRepository _repository;

        public ServiceJobController(
            ServiceJobRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(string? search)
        {
            ViewBag.Search = search;

            var jobs = _repository.Search(search ?? "");

            return View(jobs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ServiceJobCreateDto dto =
                new ServiceJobCreateDto();

            dto.ExpectedReleaseDate =
                DateTime.Now.AddHours(3);

            return View(dto);
        }

        [HttpPost]
        public IActionResult Create(ServiceJobCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            ServiceJob job = new ServiceJob
            {
                CustomerName = dto.CustomerName,
                ContactNumber = dto.ContactNumber,
                VehicleMake = dto.VehicleMake,
                VehicleModel = dto.VehicleModel,
                ModelYear = dto.ModelYear,
                PlateNumber = dto.PlateNumber.ToUpper(),
                VehicleColor = dto.VehicleColor,
                ServiceType = dto.ServiceType,
                ServiceBay = dto.ServiceBay,
                CheckInDateTime = DateTime.Now,
                ExpectedReleaseDate = dto.ExpectedReleaseDate,
                Status = "Waiting",
                Remarks = dto.Remarks
            };

            _repository.Add(job);

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            ServiceJob? job =
                _repository.GetById(id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ServiceJob? job =
                _repository.GetById(id);

            if (job == null)
            {
                return NotFound();
            }

            ServiceJobEditDto dto =
                new ServiceJobEditDto
                {
                    Id = job.Id,
                    CustomerName = job.CustomerName,
                    ContactNumber = job.ContactNumber,
                    VehicleMake = job.VehicleMake,
                    VehicleModel = job.VehicleModel,
                    ModelYear = job.ModelYear,
                    PlateNumber = job.PlateNumber,
                    VehicleColor = job.VehicleColor,
                    ServiceType = job.ServiceType,
                    ServiceBay = job.ServiceBay,
                    Status = job.Status,
                    ExpectedReleaseDate =
                        job.ExpectedReleaseDate,
                    Remarks = job.Remarks
                };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(ServiceJobEditDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            ServiceJob job = new ServiceJob
            {
                Id = dto.Id,
                CustomerName = dto.CustomerName,
                ContactNumber = dto.ContactNumber,
                VehicleMake = dto.VehicleMake,
                VehicleModel = dto.VehicleModel,
                ModelYear = dto.ModelYear,
                PlateNumber = dto.PlateNumber.ToUpper(),
                VehicleColor = dto.VehicleColor,
                ServiceType = dto.ServiceType,
                ServiceBay = dto.ServiceBay,
                Status = dto.Status,
                ExpectedReleaseDate =
                    dto.ExpectedReleaseDate,
                Remarks = dto.Remarks
            };

            _repository.Update(job);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Release(int id)
        {
            ServiceJob? job =
                _repository.GetById(id);

            if (job == null)
            {
                return NotFound();
            }

            ServiceJobReleaseDto dto =
                new ServiceJobReleaseDto
                {
                    Id = job.Id,
                    ServiceNumber =
                        job.ServiceNumber,
                    CustomerName =
                        job.CustomerName,
                    PlateNumber =
                        job.PlateNumber,
                    ReleaseDateTime =
                        DateTime.Now
                };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Release(
            ServiceJobReleaseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            _repository.Release(
                dto.Id,
                dto.ReleaseDateTime);

            return RedirectToAction("Index");
        }
    }
}