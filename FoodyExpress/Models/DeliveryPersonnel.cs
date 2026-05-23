using System;

namespace FoodyExpress.Models
{
    public class DeliveryPersonnel
    {
        public int DeliveryPersonnelID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int? VehicleID { get; set; }
        public string Password { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
