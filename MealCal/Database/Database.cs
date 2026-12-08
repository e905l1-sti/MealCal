using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    // connecting to ssms
    public class Database
    {
        public static string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=MealCalDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // These tables are owned by MealCal and are created on first use so
        // installations that already have the Users/MenuItems tables keep working.
        public static void EnsureManagementTables()
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            const string sql = @"
IF OBJECT_ID('dbo.Feedback', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Feedback (
        feedback_id INT IDENTITY(1,1) PRIMARY KEY,
        user_id INT NULL,
        order_id INT NULL,
        feedback_status NVARCHAR(20) NOT NULL DEFAULT 'Unread',
        staff_response NVARCHAR(1000) NULL,
        order_item NVARCHAR(150) NOT NULL,
        food_rating INT NOT NULL,
        portion_rating INT NOT NULL,
        pickup_rating INT NOT NULL,
        comments NVARCHAR(1000) NULL,
        submitted_at DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
IF OBJECT_ID('dbo.Sales', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales (
        sale_id INT IDENTITY(1,1) PRIMARY KEY,
        user_id INT NULL,
        order_id INT NULL,
        sale_date DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        customer_name NVARCHAR(150) NOT NULL,
        item_name NVARCHAR(150) NOT NULL,
        quantity INT NOT NULL,
        unit_price DECIMAL(10,2) NOT NULL,
        payment_status NVARCHAR(30) NOT NULL DEFAULT 'Paid'
    );
END;";
            const string orderSql = @"
IF COL_LENGTH('dbo.Feedback','user_id') IS NULL ALTER TABLE dbo.Feedback ADD user_id INT NULL;
IF COL_LENGTH('dbo.Feedback','order_id') IS NULL ALTER TABLE dbo.Feedback ADD order_id INT NULL;
IF COL_LENGTH('dbo.Feedback','feedback_status') IS NULL ALTER TABLE dbo.Feedback ADD feedback_status NVARCHAR(20) NOT NULL CONSTRAINT DF_Feedback_Status DEFAULT 'Unread';
IF COL_LENGTH('dbo.Feedback','staff_response') IS NULL ALTER TABLE dbo.Feedback ADD staff_response NVARCHAR(1000) NULL;
IF COL_LENGTH('dbo.Sales','user_id') IS NULL ALTER TABLE dbo.Sales ADD user_id INT NULL;
IF COL_LENGTH('dbo.Sales','order_id') IS NULL ALTER TABLE dbo.Sales ADD order_id INT NULL;
IF COL_LENGTH('dbo.Sales','calories') IS NULL ALTER TABLE dbo.Sales ADD calories INT NOT NULL CONSTRAINT DF_Sales_Calories DEFAULT 0;
IF OBJECT_ID('dbo.PickupOrders','U') IS NULL
BEGIN
    CREATE TABLE dbo.PickupOrders (
        order_id INT IDENTITY(1,1) PRIMARY KEY,
        user_id INT NULL,
        customer_name NVARCHAR(150) NOT NULL,
        customer_email NVARCHAR(255) NULL,
        order_date DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        pickup_time DATETIME2 NULL,
        order_status NVARCHAR(30) NOT NULL DEFAULT 'Pending'
    );
END;
IF OBJECT_ID('dbo.PickupOrderItems','U') IS NULL
BEGIN
    CREATE TABLE dbo.PickupOrderItems (
        order_item_id INT IDENTITY(1,1) PRIMARY KEY,
        order_id INT NOT NULL,
        menu_item_id INT NULL,
        item_name NVARCHAR(150) NOT NULL,
        quantity INT NOT NULL,
        unit_price DECIMAL(10,2) NOT NULL,
        calories INT NOT NULL DEFAULT 0
    );
END;
IF OBJECT_ID('dbo.StaffPreferences','U') IS NULL
BEGIN
    CREATE TABLE dbo.StaffPreferences (
        user_id INT NOT NULL PRIMARY KEY,
        low_stock_threshold INT NOT NULL DEFAULT 5,
        low_stock_alerts BIT NOT NULL DEFAULT 1,
        sold_out_alerts BIT NOT NULL DEFAULT 1,
        feedback_alerts BIT NOT NULL DEFAULT 1,
        order_alerts BIT NOT NULL DEFAULT 1,
        preparation_minutes INT NOT NULL DEFAULT 15
    );
END;
IF OBJECT_ID('dbo.SystemSettings','U') IS NULL
    CREATE TABLE dbo.SystemSettings(setting_key NVARCHAR(100) NOT NULL PRIMARY KEY,setting_value NVARCHAR(300) NOT NULL);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_PickupOrders_UserStatus' AND object_id=OBJECT_ID('dbo.PickupOrders'))
    CREATE INDEX IX_PickupOrders_UserStatus ON dbo.PickupOrders(user_id,order_status,order_date);";
            using SqlCommand command = new(sql, connection);
            command.ExecuteNonQuery();
            using SqlCommand orders = new(orderSql, connection);
            orders.ExecuteNonQuery();
        }
    }
}
