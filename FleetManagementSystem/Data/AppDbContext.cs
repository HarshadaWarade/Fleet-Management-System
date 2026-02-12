using FleetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace FleetManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<FuelLog> FuelLogs { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }
    }
}
