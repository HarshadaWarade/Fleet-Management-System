namespace FleetManagementSystem.Models
{
    public class Maintenance
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string Description { get; set; }
        public double Cost { get; set; }
        public DateTime ServiceDate { get; set; }
    }
}
