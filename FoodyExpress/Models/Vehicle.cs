using System;

namespace FoodyExpress.Models
{
    public class Vehicle
    {
        public int VehicleID { get; set; }
        public string PlateNumber { get; set; }
        public string Model { get; set; }
        public string VehicleType { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
