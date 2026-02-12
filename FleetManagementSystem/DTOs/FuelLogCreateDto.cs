namespace FleetManagementSystem.DTOs
{
    public class FuelLogCreateDto
    {
        public int VehicleId { get; set; }
        public double FuelConsumed { get; set; }
        public DateTime Date { get; set; }
    }
}
