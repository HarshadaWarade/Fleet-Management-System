namespace FleetManagementSystem.Models
{
    public class Trip
    {
        public int Id { get; set; }      
        public int VehicleId { get; set; }
        public int? DriverId { get; set; }
        public DateTime TripDate { get; set; }
        public string? StartLocation { get; set; }
        public string? EndLocation { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public double Distance { get; set; }
    }
}
