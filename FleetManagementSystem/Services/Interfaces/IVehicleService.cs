using FleetManagementSystem.Models;

namespace FleetManagementSystem.Services.Interfaces
{
    public interface IVehicleService
    {
        IEnumerable<Vehicle> GetVehicles();
        void AddVehicle(Vehicle vehicle);
    }
}
