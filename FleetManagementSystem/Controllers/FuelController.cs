using FleetManagementSystem.Data;
using FleetManagementSystem.DTOs;
using FleetManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FuelController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuelController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetFuelLogs()
        {
            return Ok(_context.FuelLogs.ToList());
        }

        [HttpPost]
        public IActionResult AddFuel(FuelLogCreateDto dto)
        {
            var fuelLog = new FuelLog
            {
                VehicleId = dto.VehicleId,
                FuelConsumed = dto.FuelConsumed,
                Date = dto.Date
            };

            _context.FuelLogs.Add(fuelLog);
            _context.SaveChanges();

            return Ok("Fuel log added successfully");
        }
    }
}