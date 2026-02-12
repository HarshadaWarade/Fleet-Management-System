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
    public class MaintenanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenanceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddMaintenance(MaintenanceCreateDto dto)
        {
            var maintenance = new Maintenance
            {
                VehicleId = dto.VehicleId,
                Description = dto.Description,
                Cost = dto.Cost,
                ServiceDate = dto.ServiceDate
            };

            _context.Maintenances.Add(maintenance);
            _context.SaveChanges();

            return Ok("Maintenance record added successfully");
        }

        [HttpGet]
        public IActionResult GetMaintenance()
        {
            return Ok(_context.Maintenances.ToList());
        }
    }
}
