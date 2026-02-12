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
    public class VehicleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehicleController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Vehicles.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var vehicle = _context.Vehicles.Find(id);
            if (vehicle == null) return NotFound();
            return Ok(vehicle);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Add(VehicleCreateDto dto)
        {
            var vehicle = new Vehicle
            {
                VIN = dto.VIN,
                Year = dto.Year,
                Model = dto.Model,
                FuelType = dto.FuelType,
                Status = dto.Status
            };

            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();

            return Ok("Vehicle added successfully");
        }
    }
}
