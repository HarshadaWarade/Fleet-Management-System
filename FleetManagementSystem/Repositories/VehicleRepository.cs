using FleetManagementSystem.Data;
using FleetManagementSystem.Models;
using FleetManagementSystem.Repositories.Interfaces;
namespace FleetManagementSystem.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly AppDbContext _context;

        public VehicleRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Vehicle> GetAll() => _context.Vehicles.ToList();

        public Vehicle GetById(int id) => _context.Vehicles.Find(id);

        public void Add(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();
        }
    }
}
