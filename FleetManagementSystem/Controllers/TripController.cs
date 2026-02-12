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
    public class TripController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TripController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Trips.ToList());
        }

        [HttpPost]
        public IActionResult Add(TripCreateDto dto)
        {
            var trip = new Trip
            {
                VehicleId = dto.VehicleId,
                DriverId = dto.DriverId,
                StartLocation = dto.StartLocation,
                EndLocation = dto.EndLocation,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Distance = dto.Distance,
                TripDate = DateTime.Now
            };

            _context.Trips.Add(trip);
            _context.SaveChanges();

            return Ok("Trip recorded successfully");
        }
    }
}
