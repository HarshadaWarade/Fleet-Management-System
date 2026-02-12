namespace FleetManagementSystem.DTOs
{
    public class VehicleReadDto
    {
        public int Id { get; set; }
        public string VIN { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string FuelType { get; set; }
        public string Status { get; set; }
    }
}
