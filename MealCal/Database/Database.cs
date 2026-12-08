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

        public static int GetDailyCalorieTarget(SqlConnection connection, int userId)
        {
            const string sql = @"
SELECT COALESCE(
    (SELECT daily_calorie_target FROM dbo.UserPreferences WHERE user_id=@userId),
    (SELECT TRY_CONVERT(INT,setting_value) FROM dbo.SystemSettings WHERE setting_key='DailyCalorieTarget'),
    2000);";
            using SqlCommand command = new(sql, connection);
            command.Parameters.AddWithValue("@userId", userId);
            object? value = command.ExecuteScalar();
            int target = value is null || value == DBNull.Value ? 2000 : Convert.ToInt32(value);
            return target > 0 ? target : 2000;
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
IF COL_LENGTH('dbo.Feedback','order_item') IS NULL ALTER TABLE dbo.Feedback ADD order_item NVARCHAR(150) NOT NULL CONSTRAINT DF_Feedback_OrderItem DEFAULT 'Unspecified';
IF COL_LENGTH('dbo.Feedback','food_rating') IS NULL ALTER TABLE dbo.Feedback ADD food_rating INT NOT NULL CONSTRAINT DF_Feedback_FoodRating DEFAULT 0;
IF COL_LENGTH('dbo.Feedback','portion_rating') IS NULL ALTER TABLE dbo.Feedback ADD portion_rating INT NOT NULL CONSTRAINT DF_Feedback_PortionRating DEFAULT 0;
IF COL_LENGTH('dbo.Feedback','pickup_rating') IS NULL ALTER TABLE dbo.Feedback ADD pickup_rating INT NOT NULL CONSTRAINT DF_Feedback_PickupRating DEFAULT 0;
IF COL_LENGTH('dbo.Feedback','comments') IS NULL ALTER TABLE dbo.Feedback ADD comments NVARCHAR(1000) NULL;
IF COL_LENGTH('dbo.Feedback','submitted_at') IS NULL ALTER TABLE dbo.Feedback ADD submitted_at DATETIME2 NOT NULL CONSTRAINT DF_Feedback_SubmittedAt DEFAULT SYSDATETIME();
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
IF OBJECT_ID('dbo.CalorieLogs','U') IS NULL
BEGIN
    CREATE TABLE dbo.CalorieLogs (
        calorie_log_id INT IDENTITY(1,1) PRIMARY KEY,
        user_id INT NOT NULL,
        item_name NVARCHAR(150) NOT NULL,
        meal_type NVARCHAR(50) NOT NULL,
        serving_quantity INT NOT NULL,
        calories_per_serving INT NOT NULL,
        logged_at DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
    CREATE INDEX IX_CalorieLogs_UserDate ON dbo.CalorieLogs(user_id,logged_at);
END;
IF OBJECT_ID('dbo.UserPreferences','U') IS NULL
BEGIN
    CREATE TABLE dbo.UserPreferences (
        user_id INT NOT NULL PRIMARY KEY,
        daily_calorie_target INT NOT NULL DEFAULT 2000,
        warn_calorie_goal BIT NOT NULL DEFAULT 1,
        vegetarian BIT NOT NULL DEFAULT 0,
        halal BIT NOT NULL DEFAULT 0,
        low_sugar BIT NOT NULL DEFAULT 0,
        nut_free BIT NOT NULL DEFAULT 0,
        pickup_window NVARCHAR(60) NOT NULL DEFAULT '12:00 PM - 1:00 PM',
        notify_order_ready BIT NOT NULL DEFAULT 1,
        notify_stock_alert BIT NOT NULL DEFAULT 1,
        notify_reward_points BIT NOT NULL DEFAULT 1
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_PickupOrders_UserStatus' AND object_id=OBJECT_ID('dbo.PickupOrders'))
    CREATE INDEX IX_PickupOrders_UserStatus ON dbo.PickupOrders(user_id,order_status,order_date);";
            using SqlCommand command = new(sql, connection);
            command.ExecuteNonQuery();
            using SqlCommand orders = new(orderSql, connection);
            orders.ExecuteNonQuery();
        }

        public static void RecordPointTransaction(SqlConnection connection, SqlTransaction transaction,
            int userId, int points, string transactionType, int? rewardId = null)
        {
            if (points <= 0) return;
            const string sql = @"
DECLARE @transactionId INT;
SELECT @transactionId = ISNULL(MAX(transaction_id), 0) + 1
FROM dbo.PointTransactions WITH (UPDLOCK, HOLDLOCK);
INSERT dbo.PointTransactions(transaction_id,user_id,reward_id,points,transaction_type,transaction_date)
VALUES(@transactionId,@userId,@rewardId,@points,@type,SYSDATETIME());";
            using SqlCommand command = new(sql, connection, transaction);
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@rewardId", (object?)rewardId ?? DBNull.Value);
            command.Parameters.AddWithValue("@points", points);
            command.Parameters.AddWithValue("@type", transactionType);
            command.ExecuteNonQuery();
        }
    }
}
