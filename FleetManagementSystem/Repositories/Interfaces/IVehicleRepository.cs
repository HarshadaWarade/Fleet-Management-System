using FleetManagementSystem.Models;

namespace FleetManagementSystem.Repositories.Interfaces
{
    public interface IVehicleRepository
    {
        IEnumerable<Vehicle> GetAll();
        Vehicle GetById(int id);
        void Add(Vehicle vehicle);
    }
}
