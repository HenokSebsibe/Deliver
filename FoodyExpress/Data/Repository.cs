using System;
using System.Collections.Generic;
using System.Data;
using FoodyExpress.Models;
using FoodyExpress.Data;

namespace FoodyExpress.Data
{
    public class Repository
    {
        // ==================== CUSTOMER OPERATIONS ====================

        public static bool CustomerLogin(string email, string password)
        {
            try
            {
                string query = $"SELECT * FROM Customer WHERE Email='{email}' AND Password='{password}' AND IsActive=1";
                DataTable dt = DatabaseConnection.ExecuteQuery(query);
                return dt != null && dt.Rows.Count > 0;
            }
            catch { return false; }
        }

        public static int GetCustomerIDByEmail(string email)
        {
            try
            {
                string query = $"SELECT CustomerID FROM Customer WHERE Email='{email}'";
                object result = DatabaseConnection.ExecuteScalar(query);
                return result != null ? int.Parse(result.ToString()) : 0;
            }
            catch { return 0; }
        }

        public static Customer GetCustomerByID(int customerID)
        {
            try
            {
                string query = $"SELECT * FROM Customer WHERE CustomerID={customerID}";
                DataTable dt = DatabaseConnection.ExecuteQuery(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    return new Customer
                    {
                        CustomerID = (int)dt.Rows[0]["CustomerID"],
                        Name = dt.Rows[0]["Name"].ToString(),
                        Email = dt.Rows[0]["Email"].ToString(),
                        Phone = dt.Rows[0]["Phone"].ToString(),
                        Address = dt.Rows[0]["Address"].ToString(),
                        Password = dt.Rows[0]["Password"].ToString(),
                        IsActive = (bool)dt.Rows[0]["IsActive"]
                    };
                }
                return null;
            }
            catch { return null; }
        }

        public static bool RegisterCustomer(Customer customer)
        {
            try
            {
                string query = $"INSERT INTO Customer (Name, Email, Phone, Address, Password, IsActive) " +
                              $"VALUES ('{customer.Name}', '{customer.Email}', '{customer.Phone}', " +
                              $"'{customer.Address}', '{customer.Password}', 1)";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static DataTable GetAllCustomers()
        {
            try
            {
                string query = "SELECT * FROM Customer WHERE IsActive=1";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static bool UpdateCustomer(Customer customer)
        {
            try
            {
                string query = $"UPDATE Customer SET Name='{customer.Name}', Phone='{customer.Phone}', " +
                              $"Address='{customer.Address}' WHERE CustomerID={customer.CustomerID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool DeleteCustomer(int customerID)
        {
            try
            {
                string query = $"UPDATE Customer SET IsActive=0 WHERE CustomerID={customerID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        // ==================== ADMIN OPERATIONS ====================

        public static bool AdminLogin(string username, string password)
        {
            try
            {
                string query = $"SELECT * FROM Admin WHERE Username='{username}' AND Password='{password}'";
                DataTable dt = DatabaseConnection.ExecuteQuery(query);
                return dt != null && dt.Rows.Count > 0;
            }
            catch { return false; }
        }

        // ==================== RESTAURANT OPERATIONS ====================

        public static DataTable GetAllRestaurants()
        {
            try
            {
                string query = "SELECT * FROM Restaurant WHERE IsActive=1";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static bool AddRestaurant(Restaurant restaurant)
        {
            try
            {
                string query = $"INSERT INTO Restaurant (RestaurantName, Address, Phone, Email, City, IsActive) " +
                              $"VALUES ('{restaurant.RestaurantName}', '{restaurant.Address}', '{restaurant.Phone}', " +
                              $"'{restaurant.Email}', '{restaurant.City}', 1)";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool UpdateRestaurant(Restaurant restaurant)
        {
            try
            {
                string query = $"UPDATE Restaurant SET RestaurantName='{restaurant.RestaurantName}', " +
                              $"Address='{restaurant.Address}', Phone='{restaurant.Phone}', " +
                              $"Email='{restaurant.Email}', City='{restaurant.City}' WHERE RestaurantID={restaurant.RestaurantID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool DeleteRestaurant(int restaurantID)
        {
            try
            {
                string query = $"UPDATE Restaurant SET IsActive=0 WHERE RestaurantID={restaurantID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        // ==================== MENU ITEM OPERATIONS ====================

        public static DataTable GetMenuItemsByRestaurant(int restaurantID)
        {
            try
            {
                string query = $"SELECT * FROM MenuItem WHERE RestaurantID={restaurantID} AND IsAvailable=1";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static bool AddMenuItem(MenuItem item)
        {
            try
            {
                string query = $"INSERT INTO MenuItem (RestaurantID, ItemName, Description, Price, IsAvailable) " +
                              $"VALUES ({item.RestaurantID}, '{item.ItemName}', '{item.Description}', {item.Price}, 1)";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool UpdateMenuItem(MenuItem item)
        {
            try
            {
                string query = $"UPDATE MenuItem SET ItemName='{item.ItemName}', Description='{item.Description}', " +
                              $"Price={item.Price}, IsAvailable={(item.IsAvailable ? 1 : 0)} WHERE MenuItemID={item.MenuItemID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool DeleteMenuItem(int menuItemID)
        {
            try
            {
                string query = $"UPDATE MenuItem SET IsAvailable=0 WHERE MenuItemID={menuItemID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        // ==================== ORDER OPERATIONS ====================

        public static DataTable GetCustomerOrders(int customerID)
        {
            try
            {
                string query = $"SELECT o.*, r.RestaurantName FROM [Order] o " +
                              $"JOIN Restaurant r ON o.RestaurantID = r.RestaurantID " +
                              $"WHERE o.CustomerID={customerID} ORDER BY o.OrderDate DESC";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static DataTable GetAllOrders()
        {
            try
            {
                string query = "SELECT o.*, c.Name as CustomerName, r.RestaurantName FROM [Order] o " +
                              "JOIN Customer c ON o.CustomerID = c.CustomerID " +
                              "JOIN Restaurant r ON o.RestaurantID = r.RestaurantID " +
                              "ORDER BY o.OrderDate DESC";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static int PlaceOrder(Order order)
        {
            try
            {
                string query = $"INSERT INTO [Order] (CustomerID, RestaurantID, DeliveryAddress, Status, TotalAmount) " +
                              $"VALUES ({order.CustomerID}, {order.RestaurantID}, '{order.DeliveryAddress}', 'Pending', {order.TotalAmount}); " +
                              $"SELECT @@IDENTITY";
                object result = DatabaseConnection.ExecuteScalar(query);
                return result != null ? int.Parse(result.ToString()) : 0;
            }
            catch { return 0; }
        }

        public static bool UpdateOrderStatus(int orderID, string status)
        {
            try
            {
                string query = $"UPDATE [Order] SET Status='{status}' WHERE OrderID={orderID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static bool AssignDelivery(int orderID, int deliveryPersonnelID)
        {
            try
            {
                string query = $"UPDATE [Order] SET DeliveryPersonnelID={deliveryPersonnelID}, Status='Assigned' WHERE OrderID={orderID}";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        // ==================== DELIVERY PERSONNEL OPERATIONS ====================

        public static bool DeliveryLogin(string email, string password)
        {
            try
            {
                string query = $"SELECT * FROM DeliveryPersonnel WHERE Email='{email}' AND Password='{password}'";
                DataTable dt = DatabaseConnection.ExecuteQuery(query);
                return dt != null && dt.Rows.Count > 0;
            }
            catch { return false; }
        }

        public static int GetDeliveryPersonnelIDByEmail(string email)
        {
            try
            {
                string query = $"SELECT DeliveryPersonnelID FROM DeliveryPersonnel WHERE Email='{email}'";
                object result = DatabaseConnection.ExecuteScalar(query);
                return result != null ? int.Parse(result.ToString()) : 0;
            }
            catch { return 0; }
        }

        public static DataTable GetDeliveryPersonnelOrders(int deliveryPersonnelID)
        {
            try
            {
                string query = $"SELECT o.*, c.Name as CustomerName, c.Address FROM [Order] o " +
                              $"JOIN Customer c ON o.CustomerID = c.CustomerID " +
                              $"WHERE o.DeliveryPersonnelID={deliveryPersonnelID} ORDER BY o.OrderDate DESC";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static DataTable GetAllDeliveryPersonnel()
        {
            try
            {
                string query = "SELECT dp.*, v.PlateNumber, v.Model FROM DeliveryPersonnel dp " +
                              "LEFT JOIN Vehicle v ON dp.VehicleID = v.VehicleID";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }

        public static bool AddDeliveryPersonnel(DeliveryPersonnel delivery)
        {
            try
            {
                string query = $"INSERT INTO DeliveryPersonnel (Name, Email, Phone, VehicleID, Password, IsAvailable) " +
                              $"VALUES ('{delivery.Name}', '{delivery.Email}', '{delivery.Phone}', {delivery.VehicleID}, " +
                              $"'{delivery.Password}', 1)";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        // ==================== NOTIFICATION OPERATIONS ====================

        public static bool SendNotification(Notification notification)
        {
            try
            {
                string query = $"INSERT INTO Notification (RecipientType, RecipientID, Message, IsRead) " +
                              $"VALUES ('{notification.RecipientType}', {notification.RecipientID}, '{notification.Message}', 0)";
                return DatabaseConnection.ExecuteNonQuery(query);
            }
            catch { return false; }
        }

        public static DataTable GetNotifications(string recipientType, int recipientID)
        {
            try
            {
                string query = $"SELECT * FROM Notification WHERE RecipientType='{recipientType}' AND RecipientID={recipientID} " +
                              $"ORDER BY CreatedDate DESC";
                return DatabaseConnection.ExecuteQuery(query);
            }
            catch { return null; }
        }
    }
}
