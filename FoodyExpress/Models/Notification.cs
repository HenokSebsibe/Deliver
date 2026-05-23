using System;

namespace FoodyExpress.Models
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public string RecipientType { get; set; }  // 'Customer', 'Admin', 'DeliveryPersonnel'
        public int RecipientID { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
