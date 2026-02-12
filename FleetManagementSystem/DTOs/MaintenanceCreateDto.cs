namespace FleetManagementSystem.DTOs
{
    public class MaintenanceCreateDto
    {
        public int VehicleId { get; set; }
        public string Description { get; set; }
        public double Cost { get; set; }
        public DateTime ServiceDate { get; set; }
    }
}
