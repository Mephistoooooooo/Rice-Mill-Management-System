using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace RiceFlow_Management_System
{
    public static class DataBaseHelper
    {
        private static string ConnectionString =>
            "Data Source=Mephisto\\SQLEXPRESS;Initial Catalog=RiceFlowDB;Integrated Security=True;";

        private static SqlConnection GetConnection() =>
            new SqlConnection(ConnectionString);

        public static string ValidateLogin(string username, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Username=@u AND Password=@p AND IsActive=1";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    return cmd.ExecuteScalar() as string;
                }
            }
        }

        public static int GetUserId(string username)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id FROM Users WHERE Username=@u AND IsActive=1";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }
        public static List<User> GetUsers()
        {
            var list = new List<User>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT * FROM Users WHERE IsActive=1 ORDER BY Username", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapUser(r));
            }
            return list;
        }

        private static User MapUser(SqlDataReader r) => new User
        {
            Id = (int)r["Id"],
            Username = r["Username"].ToString(),
            FullName = r["FullName"].ToString(),
            Password = r["Password"].ToString(),
            Role = r["Role"].ToString()
        };

        public static void AddUser(User u)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string checkSql = "SELECT Id, IsActive FROM Users WHERE Username=@username";
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", u.Username);
                    using (var reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int existingId = (int)reader["Id"];
                            int isActive = Convert.ToInt32(reader["IsActive"]);
                            reader.Close();

                            if (isActive == 1)
                                throw new Exception($"Username '{u.Username}' is already in use.");

                            // Reactivate soft-deleted user
                            string reactivateSql = @"UPDATE Users
                                SET FullName=@fullname, Password=@password, Role=@role, IsActive=1
                                WHERE Id=@id";
                            using (var reCmd = new SqlCommand(reactivateSql, conn))
                            {
                                reCmd.Parameters.AddWithValue("@fullname", u.FullName ?? "");
                                reCmd.Parameters.AddWithValue("@password", u.Password);
                                reCmd.Parameters.AddWithValue("@role", u.Role);
                                reCmd.Parameters.AddWithValue("@id", existingId);
                                reCmd.ExecuteNonQuery();
                                u.Id = existingId;
                            }
                            return;
                        }
                        reader.Close();
                    }
                }

                string insertSql = @"INSERT INTO Users (Username, FullName, Password, Role)
                                     VALUES (@username, @fullname, @password, @role);
                                     SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", u.Username);
                    cmd.Parameters.AddWithValue("@fullname", u.FullName ?? "");
                    cmd.Parameters.AddWithValue("@password", u.Password);
                    cmd.Parameters.AddWithValue("@role", u.Role);
                    u.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateUser(User u)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Users
                               SET Username=@username, FullName=@fullname,
                                   Password=@password, Role=@role
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.Id);
                    cmd.Parameters.AddWithValue("@username", u.Username);
                    cmd.Parameters.AddWithValue("@fullname", u.FullName ?? "");
                    cmd.Parameters.AddWithValue("@password", u.Password);
                    cmd.Parameters.AddWithValue("@role", u.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteUser(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Users SET IsActive=0 WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static Product MapProduct(SqlDataReader r) => new Product
        {
            Id = (int)r["Id"],
            Name = r["Name"].ToString(),
            RiceType = r["RiceType"].ToString(),
            Stock = Convert.ToDouble(r["Stock"]),
            Price = Convert.ToDouble(r["Price"]),
            InitialPrice = Convert.ToDouble(r["InitialPrice"]),
            Threshold = Convert.ToDouble(r["Threshold"])
        };

        public static List<Product> GetProducts()
        {
            var list = new List<Product>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT * FROM Products WHERE IsActive=1 ORDER BY Name", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapProduct(r));
            }
            return list;
        }

        public static void AddProduct(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Products (Name, RiceType, Stock, Price, InitialPrice, Threshold)
                               VALUES (@name,@riceType,@stock,@price,@initPrice,@threshold);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", p.Name);
                    cmd.Parameters.AddWithValue("@riceType", (object)p.RiceType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stock", p.Stock);
                    cmd.Parameters.AddWithValue("@price", p.Price);
                    cmd.Parameters.AddWithValue("@initPrice", p.Price); // InitialPrice = Price on creation
                    cmd.Parameters.AddWithValue("@threshold", p.Threshold);
                    p.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateProduct(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Products
                               SET Name=@name, RiceType=@riceType, Stock=@stock,
                                   Price=@price, Threshold=@threshold
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.Parameters.AddWithValue("@name", p.Name);
                    cmd.Parameters.AddWithValue("@riceType", (object)p.RiceType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stock", p.Stock);
                    cmd.Parameters.AddWithValue("@price", p.Price);
                    cmd.Parameters.AddWithValue("@threshold", p.Threshold);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteProduct(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Products SET IsActive=0 WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static Customer MapCustomer(SqlDataReader r) => new Customer
        {
            Id = (int)r["Id"],
            Name = r["Name"].ToString(),
            Address = r["Address"].ToString(),
            ContactNumber = r["ContactNumber"].ToString()
        };

        public static List<Customer> GetCustomers()
        {
            var list = new List<Customer>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Customers ORDER BY Name", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapCustomer(r));
            }
            return list;
        }

        public static void AddCustomer(Customer c)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Customers (Name, Address, ContactNumber)
                               VALUES (@name,@address,@contact);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", c.Name);
                    cmd.Parameters.AddWithValue("@address", (object)c.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@contact", (object)c.ContactNumber ?? DBNull.Value);
                    c.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateCustomer(Customer c)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Customers
                               SET Name=@name, Address=@address, ContactNumber=@contact
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.Parameters.AddWithValue("@name", c.Name);
                    cmd.Parameters.AddWithValue("@address", (object)c.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@contact", (object)c.ContactNumber ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteCustomer(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Customers WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<MillingSchedule> GetMillingSchedules()
        {
            var list = new List<MillingSchedule>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT ms.Id, ms.CustomerId, ms.ScheduleDate, ms.DeliveryDate,
                                      ms.MillingType, ms.QuantityKg, ms.Status,
                                      c.Name, c.Address, c.ContactNumber
                               FROM MillingSchedules ms
                               JOIN Customers c ON ms.CustomerId = c.Id
                               ORDER BY ms.ScheduleDate DESC";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new MillingSchedule
                        {
                            Id = (int)r["Id"],
                            ScheduleDate = (DateTime)r["ScheduleDate"],
                            DeliveryDate = (DateTime)r["DeliveryDate"],
                            MillingType = r["MillingType"].ToString(),
                            QuantityKg = Convert.ToDouble(r["QuantityKg"]),
                            Status = r["Status"].ToString(),
                            Customer = new Customer
                            {
                                Id = (int)r["CustomerId"],
                                Name = r["Name"].ToString(),
                                Address = r["Address"].ToString(),
                                ContactNumber = r["ContactNumber"].ToString()
                            }
                        });
            }
            return list;
        }

        public static void AddMillingSchedule(MillingSchedule s)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO MillingSchedules
                               (CustomerId, ScheduleDate, DeliveryDate, MillingType, QuantityKg, Status)
                               VALUES (@cid,@date,@delivery,@type,@qty,@status);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", s.Customer.Id);
                    cmd.Parameters.AddWithValue("@date", s.ScheduleDate);
                    cmd.Parameters.AddWithValue("@delivery", s.DeliveryDate);
                    cmd.Parameters.AddWithValue("@type", (object)s.MillingType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@qty", s.QuantityKg);
                    cmd.Parameters.AddWithValue("@status", s.Status ?? "Pending");
                    s.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateMillingSchedule(MillingSchedule s)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE MillingSchedules
                               SET CustomerId=@cid, ScheduleDate=@date, DeliveryDate=@delivery,
                                   MillingType=@type, QuantityKg=@qty, Status=@status
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.Parameters.AddWithValue("@cid", s.Customer.Id);
                    cmd.Parameters.AddWithValue("@date", s.ScheduleDate);
                    cmd.Parameters.AddWithValue("@delivery", s.DeliveryDate);
                    cmd.Parameters.AddWithValue("@type", (object)s.MillingType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@qty", s.QuantityKg);
                    cmd.Parameters.AddWithValue("@status", s.Status ?? "Pending");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteMillingSchedule(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM MillingSchedules WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Order> GetOrders()
        {
            var list = new List<Order>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT o.Id, o.QuantityKg, o.TotalAmount, o.Date, o.Status, o.SessionId,
                                      o.CustomerId,
                                      c.Name AS CustName, c.Address, c.ContactNumber,
                                      o.ProductId,
                                      p.Name AS ProdName, p.RiceType, p.Stock,
                                      p.Price, p.InitialPrice, p.Threshold
                               FROM Orders o
                               JOIN Customers c ON o.CustomerId = c.Id
                               JOIN Products  p ON o.ProductId  = p.Id
                               ORDER BY o.Date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Order
                        {
                            Id = (int)r["Id"],
                            QuantityKg = Convert.ToDouble(r["QuantityKg"]),
                            TotalAmount = Convert.ToDouble(r["TotalAmount"]),
                            Date = (DateTime)r["Date"],
                            Status = r["Status"].ToString(),
                            SessionId = r["SessionId"] == DBNull.Value ? "" : r["SessionId"].ToString(),
                            Customer = new Customer
                            {
                                Id = (int)r["CustomerId"],
                                Name = r["CustName"].ToString(),
                                Address = r["Address"].ToString(),
                                ContactNumber = r["ContactNumber"].ToString()
                            },
                            Product = new Product
                            {
                                Id = (int)r["ProductId"],
                                Name = r["ProdName"].ToString(),
                                RiceType = r["RiceType"].ToString(),
                                Stock = Convert.ToDouble(r["Stock"]),
                                Price = Convert.ToDouble(r["Price"]),
                                InitialPrice = Convert.ToDouble(r["InitialPrice"]),
                                Threshold = Convert.ToDouble(r["Threshold"])
                            }
                        });
            }
            return list;
        }

        public static void AddOrder(Order o)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Orders
                               (CustomerId, ProductId, QuantityKg, TotalAmount, Date, Status, SessionId)
                               VALUES (@cid,@pid,@qty,@total,@date,@status,@session);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", o.Customer.Id);
                    cmd.Parameters.AddWithValue("@pid", o.Product.Id);
                    cmd.Parameters.AddWithValue("@qty", o.QuantityKg);
                    cmd.Parameters.AddWithValue("@total", o.TotalAmount);
                    cmd.Parameters.AddWithValue("@date", o.Date);
                    cmd.Parameters.AddWithValue("@status", o.Status ?? "Completed");
                    cmd.Parameters.AddWithValue("@session", (object)o.SessionId ?? DBNull.Value);
                    o.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateOrder(Order o)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Orders
                               SET CustomerId=@cid, ProductId=@pid, QuantityKg=@qty,
                                   TotalAmount=@total, Date=@date, Status=@status
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", o.Id);
                    cmd.Parameters.AddWithValue("@cid", o.Customer.Id);
                    cmd.Parameters.AddWithValue("@pid", o.Product.Id);
                    cmd.Parameters.AddWithValue("@qty", o.QuantityKg);
                    cmd.Parameters.AddWithValue("@total", o.TotalAmount);
                    cmd.Parameters.AddWithValue("@date", o.Date);
                    cmd.Parameters.AddWithValue("@status", o.Status ?? "Completed");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOrder(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Orders WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Expense> GetExpenses()
        {
            var list = new List<Expense>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Expenses ORDER BY Date DESC", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Expense
                        {
                            Id = (int)r["Id"],
                            Type = r["Type"].ToString(),
                            Amount = Convert.ToDouble(r["Amount"]),
                            Date = (DateTime)r["Date"],
                            Notes = r["Notes"] == DBNull.Value ? "" : r["Notes"].ToString(),
                            MillingScheduleId = r["MillingScheduleId"] == DBNull.Value
                                                    ? 0 : (int)r["MillingScheduleId"]
                        });
            }
            return list;
        }

        public static List<Expense> GetExpenses(DateTime from, DateTime to)
        {
            var list = new List<Expense>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Expenses WHERE Date >= @from AND Date < @to ORDER BY Date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date.AddDays(1));
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Expense
                            {
                                Id = (int)r["Id"],
                                Type = r["Type"].ToString(),
                                Amount = Convert.ToDouble(r["Amount"]),
                                Date = (DateTime)r["Date"],
                                Notes = r["Notes"] == DBNull.Value ? "" : r["Notes"].ToString(),
                                MillingScheduleId = r["MillingScheduleId"] == DBNull.Value
                                                        ? 0 : (int)r["MillingScheduleId"]
                            });
                }
            }
            return list;
        }

        public static void AddExpense(Expense ex)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Expenses (Type, Amount, Date, Notes, MillingScheduleId)
                               VALUES (@type,@amount,@date,@notes,@msid);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@type", ex.Type);
                    cmd.Parameters.AddWithValue("@amount", ex.Amount);
                    cmd.Parameters.AddWithValue("@date", ex.Date);
                    cmd.Parameters.AddWithValue("@notes", (object)ex.Notes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@msid", ex.MillingScheduleId == 0
                                                               ? (object)DBNull.Value
                                                               : ex.MillingScheduleId);
                    ex.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateExpense(Expense ex)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Expenses
                               SET Type=@type, Amount=@amount, Date=@date,
                                   Notes=@notes, MillingScheduleId=@msid
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", ex.Id);
                    cmd.Parameters.AddWithValue("@type", ex.Type);
                    cmd.Parameters.AddWithValue("@amount", ex.Amount);
                    cmd.Parameters.AddWithValue("@date", ex.Date);
                    cmd.Parameters.AddWithValue("@notes", (object)ex.Notes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@msid", ex.MillingScheduleId == 0
                                                               ? (object)DBNull.Value
                                                               : ex.MillingScheduleId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteExpense(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Expenses WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<ActivityLog> GetActivityLogs()
        {
            var list = new List<ActivityLog>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT al.Activity_Id, al.User_Id, al.Action, al.Action_Type,
                                      al.Timestamp, al.Details, u.Username, u.Role
                               FROM ACTIVITY_LOG al
                               JOIN Users u ON al.User_Id = u.Id
                               ORDER BY al.Timestamp DESC";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ActivityLog
                        {
                            Id = (int)r["Activity_Id"],
                            UserId = (int)r["User_Id"],
                            Username = r["Username"].ToString(),
                            Role = r["Role"].ToString(),
                            Action = r["Action"].ToString(),
                            ActionType = r["Action_Type"].ToString(),
                            Timestamp = (DateTime)r["Timestamp"],
                            Details = r["Details"] == DBNull.Value ? "" : r["Details"].ToString()
                        });
            }
            return list;
        }

        public static void LogActivity(int userId, string action, string actionType, string details = "")
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO ACTIVITY_LOG (User_Id, Action, Action_Type, Timestamp, Details)
                               VALUES (@uid,@action,@atype,@ts,@details)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@atype", actionType);
                    cmd.Parameters.AddWithValue("@ts", DateTime.Now);
                    cmd.Parameters.AddWithValue("@details", (object)details ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static string GetFullName(int userId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT FullName FROM Users WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                var result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "";
            }
        }

        public static List<TransactionLog> GetTransactionLogs()
        {
            var list = new List<TransactionLog>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT tl.Transaction_Id, tl.Order_Id, tl.Customer_Id, tl.Product_Id,
                                      tl.User_Id, tl.Transaction_Type, tl.Date,
                                      tl.Quantity_Kg, tl.Price_Per_Kg, tl.Total_Amount,
                                      tl.Status, tl.SessionId,
                                      c.Name AS CustName,
                                      p.Name AS ProdName,
                                      u.Username
                               FROM TRANSACTION_LOG tl
                               JOIN Customers c ON tl.Customer_Id = c.Id
                               JOIN Products  p ON tl.Product_Id  = p.Id
                               JOIN Users     u ON tl.User_Id     = u.Id
                               ORDER BY tl.Date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new TransactionLog
                        {
                            TransactionId = (int)r["Transaction_Id"],
                            OrderId = r["Order_Id"] == DBNull.Value ? (int?)null : (int)r["Order_Id"],
                            CustomerId = (int)r["Customer_Id"],
                            CustomerName = r["CustName"].ToString(),
                            ProductId = (int)r["Product_Id"],
                            ProductName = r["ProdName"].ToString(),
                            UserId = (int)r["User_Id"],
                            Username = r["Username"].ToString(),
                            TransactionType = r["Transaction_Type"].ToString(),
                            Date = (DateTime)r["Date"],
                            QuantityKg = Convert.ToDouble(r["Quantity_Kg"]),
                            PricePerKg = Convert.ToDouble(r["Price_Per_Kg"]),
                            TotalAmount = Convert.ToDouble(r["Total_Amount"]),
                            Status = r["Status"].ToString(),
                            SessionId = r["SessionId"] == DBNull.Value ? "" : r["SessionId"].ToString()
                        });
            }
            return list;
        }

        /// <summary>Returns transaction logs filtered by date range.</summary>
        public static List<TransactionLog> GetTransactionLogs(DateTime from, DateTime to)
        {
            var list = new List<TransactionLog>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT tl.Transaction_Id, tl.Order_Id, tl.Customer_Id, tl.Product_Id,
                                      tl.User_Id, tl.Transaction_Type, tl.Date,
                                      tl.Quantity_Kg, tl.Price_Per_Kg, tl.Total_Amount,
                                      tl.Status, tl.SessionId,
                                      c.Name AS CustName,
                                      p.Name AS ProdName,
                                      u.Username
                               FROM TRANSACTION_LOG tl
                               JOIN Customers c ON tl.Customer_Id = c.Id
                               JOIN Products  p ON tl.Product_Id  = p.Id
                               JOIN Users     u ON tl.User_Id     = u.Id
                               WHERE tl.Date >= @from AND tl.Date < @to
                               ORDER BY tl.Date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date.AddDays(1));
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new TransactionLog
                            {
                                TransactionId = (int)r["Transaction_Id"],
                                OrderId = r["Order_Id"] == DBNull.Value ? (int?)null : (int)r["Order_Id"],
                                CustomerId = (int)r["Customer_Id"],
                                CustomerName = r["CustName"].ToString(),
                                ProductId = (int)r["Product_Id"],
                                ProductName = r["ProdName"].ToString(),
                                UserId = (int)r["User_Id"],
                                Username = r["Username"].ToString(),
                                TransactionType = r["Transaction_Type"].ToString(),
                                Date = (DateTime)r["Date"],
                                QuantityKg = Convert.ToDouble(r["Quantity_Kg"]),
                                PricePerKg = Convert.ToDouble(r["Price_Per_Kg"]),
                                TotalAmount = Convert.ToDouble(r["Total_Amount"]),
                                Status = r["Status"].ToString(),
                                SessionId = r["SessionId"] == DBNull.Value ? "" : r["SessionId"].ToString()
                            });
                }
            }
            return list;
        }

        public static void LogTransaction(int? orderId, int customerId, int productId,
                                          int userId, string transactionType,
                                          double quantityKg, double pricePerKg,
                                          double totalAmount, string status = "Completed",
                                          string sessionId = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO TRANSACTION_LOG
                               (Order_Id, Customer_Id, Product_Id, User_Id, Transaction_Type,
                                Date, Quantity_Kg, Price_Per_Kg, Total_Amount, Status, SessionId)
                               VALUES
                               (@oid,@cid,@pid,@uid,@ttype,@date,@qty,@ppkg,@total,@status,@session)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@oid", orderId.HasValue ? (object)orderId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@ttype", transactionType);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@qty", quantityKg);
                    cmd.Parameters.AddWithValue("@ppkg", pricePerKg);
                    cmd.Parameters.AddWithValue("@total", totalAmount);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@session", (object)sessionId ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Order> GetOrders(DateTime from, DateTime to)
        {
            var list = new List<Order>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT o.Id, o.QuantityKg, o.TotalAmount, o.Date, o.Status, o.SessionId,
                                      o.CustomerId,
                                      c.Name AS CustName, c.Address, c.ContactNumber,
                                      o.ProductId,
                                      p.Name AS ProdName, p.RiceType, p.Stock,
                                      p.Price, p.InitialPrice, p.Threshold
                               FROM Orders o
                               JOIN Customers c ON o.CustomerId = c.Id
                               JOIN Products  p ON o.ProductId  = p.Id
                               WHERE o.Date >= @from AND o.Date < @to
                               ORDER BY o.Date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date.AddDays(1));
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Order
                            {
                                Id = (int)r["Id"],
                                QuantityKg = Convert.ToDouble(r["QuantityKg"]),
                                TotalAmount = Convert.ToDouble(r["TotalAmount"]),
                                Date = (DateTime)r["Date"],
                                Status = r["Status"].ToString(),
                                SessionId = r["SessionId"] == DBNull.Value ? "" : r["SessionId"].ToString(),
                                Customer = new Customer
                                {
                                    Id = (int)r["CustomerId"],
                                    Name = r["CustName"].ToString(),
                                    Address = r["Address"].ToString(),
                                    ContactNumber = r["ContactNumber"].ToString()
                                },
                                Product = new Product
                                {
                                    Id = (int)r["ProductId"],
                                    Name = r["ProdName"].ToString(),
                                    RiceType = r["RiceType"].ToString(),
                                    Stock = Convert.ToDouble(r["Stock"]),
                                    Price = Convert.ToDouble(r["Price"]),
                                    InitialPrice = Convert.ToDouble(r["InitialPrice"]),
                                    Threshold = Convert.ToDouble(r["Threshold"])
                                }
                            });
                }
            }
            return list;
        }
    }
}