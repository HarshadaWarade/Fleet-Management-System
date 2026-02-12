using FleetManagementSystem.Data;
using FleetManagementSystem.DTOs;
using FleetManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DriverController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DriverController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetDrivers()
        {
            var drivers = _context.Drivers
                .Select(d => new DriverReadDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    LicenseNumber = d.LicenseNumber
                })
                .ToList();

            return Ok(drivers);
        }

        [HttpPost]
        public IActionResult AddDriver(DriverCreateDto dto)
        {
            var driver = new Driver
            {
                Name = dto.Name,
                LicenseNumber = dto.LicenseNumber
            };

            _context.Drivers.Add(driver);
            _context.SaveChanges();

            return Ok(new { message = "Driver added successfully" });
        }

        [HttpGet("{id}")]
        public IActionResult GetDriverById(int id)
        {
            var driver = _context.Drivers.Find(id);

            if (driver == null)
                return NotFound("Driver not found");

            var driverDto = new DriverReadDto
            {
                Id = driver.Id,
                Name = driver.Name,
                LicenseNumber = driver.LicenseNumber
            };

            return Ok(driverDto);
        }

    }
}
