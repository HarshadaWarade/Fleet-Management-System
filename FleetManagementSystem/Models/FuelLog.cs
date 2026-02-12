namespace FleetManagementSystem.Models
{
    public class FuelLog
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public double FuelConsumed { get; set; }
        public DateTime Date { get; set; }
    }
}
