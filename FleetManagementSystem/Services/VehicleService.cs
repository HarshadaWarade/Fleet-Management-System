using FleetManagementSystem.Models;
using FleetManagementSystem.Repositories.Interfaces;
using FleetManagementSystem.Services.Interfaces;

namespace FleetManagementSystem.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _repo;

        public VehicleService(IVehicleRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Vehicle> GetVehicles() => _repo.GetAll();

        public void AddVehicle(Vehicle vehicle) => _repo.Add(vehicle);
    }
}
