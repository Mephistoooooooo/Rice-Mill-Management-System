using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public static class DataBaseHelper
    {
        private static string ConnectionString => 
            "Data Source=DESKTOP-8SDV07R\\SQLEXPRESS;Initial Catalog=RiceFlowDB;Integrated Security=True;";

        private static SqlConnection GetConnection() =>
            new SqlConnection(ConnectionString);

        public static string ValidateLogin(string username, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Username=@u AND Password=@p";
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
                string sql = "SELECT Id FROM Users WHERE Username=@u";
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
                using (var cmd = new SqlCommand("SELECT * FROM Users ORDER BY Username", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new User
                        {
                            Id = (int)r["Id"],
                            Username = r["Username"].ToString(),
                            Password = r["Password"].ToString(),
                            Role = r["Role"].ToString()
                        });
            }
            return list;
        }

        public static void AddUser(User u)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Users (Username, Password, Role)
                               VALUES (@username, @password, @role);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", u.Username);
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
                string sql = @"UPDATE Users SET Username=@username, Password=@password, Role=@role
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", u.Id);
                    cmd.Parameters.AddWithValue("@username", u.Username);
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
                using (var cmd = new SqlCommand("DELETE FROM ACTIVITY_LOG WHERE User_Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand("DELETE FROM TRANSACTION_LOG WHERE User_Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand("DELETE FROM Users WHERE Id=@id", conn))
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
            Threshold = Convert.ToDouble(r["Threshold"])
        };

        public static List<Product> GetProducts()
        {
            var list = new List<Product>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Products ORDER BY Name", conn))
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
                string sql = @"INSERT INTO Products (Name, RiceType, Stock, Price, Threshold)
                               VALUES (@name,@riceType,@stock,@price,@threshold);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", p.Name);
                    cmd.Parameters.AddWithValue("@riceType", (object)p.RiceType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@stock", p.Stock);
                    cmd.Parameters.AddWithValue("@price", p.Price);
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
                               SET Name=@name,RiceType=@riceType,Stock=@stock,Price=@price,Threshold=@threshold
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
                using (var cmd = new SqlCommand("DELETE FROM Products WHERE Id=@id", conn))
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
                string sql = @"UPDATE Customers SET Name=@name,Address=@address,ContactNumber=@contact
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
                string sql = @"SELECT ms.Id, ms.CustomerId, ms.ScheduleDate, ms.MillingType,
                                      ms.QuantityKg, ms.Status,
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
                string sql = @"INSERT INTO MillingSchedules (CustomerId,ScheduleDate,MillingType,QuantityKg,Status)
                               VALUES (@cid,@date,@type,@qty,@status);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", s.Customer.Id);
                    cmd.Parameters.AddWithValue("@date", s.ScheduleDate);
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
                               SET CustomerId=@cid,ScheduleDate=@date,MillingType=@type,
                                   QuantityKg=@qty,Status=@status
                               WHERE Id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.Parameters.AddWithValue("@cid", s.Customer.Id);
                    cmd.Parameters.AddWithValue("@date", s.ScheduleDate);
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
                string sql = @"SELECT o.Id, o.QuantityKg, o.TotalAmount, o.Date, o.Status,
                                      o.CustomerId,
                                      c.Name AS CustName, c.Address, c.ContactNumber,
                                      o.ProductId,
                                      p.Name AS ProdName, p.RiceType, p.Stock, p.Price, p.Threshold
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
                string sql = @"INSERT INTO Orders (CustomerId,ProductId,QuantityKg,TotalAmount,Date,Status)
                               VALUES (@cid,@pid,@qty,@total,@date,@status);
                               SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", o.Customer.Id);
                    cmd.Parameters.AddWithValue("@pid", o.Product.Id);
                    cmd.Parameters.AddWithValue("@qty", o.QuantityKg);
                    cmd.Parameters.AddWithValue("@total", o.TotalAmount);
                    cmd.Parameters.AddWithValue("@date", o.Date);
                    cmd.Parameters.AddWithValue("@status", o.Status ?? "Completed");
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
                               SET CustomerId=@cid,ProductId=@pid,QuantityKg=@qty,
                                   TotalAmount=@total,Date=@date,Status=@status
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

        public static void AddExpense(Expense ex)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Expenses (Type,Amount,Date,Notes,MillingScheduleId)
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
                               SET Type=@type,Amount=@amount,Date=@date,Notes=@notes,MillingScheduleId=@msid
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
                               VALUES (@uid, @action, @atype, @ts, @details)";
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

        public static List<TransactionLog> GetTransactionLogs()
        {
            var list = new List<TransactionLog>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT tl.Transaction_Id, tl.Order_Id, tl.Customer_Id, tl.Product_Id,
                                      tl.User_Id, tl.Transaction_Type, tl.Date,
                                      tl.Quantity_Kg, tl.Price_Per_Kg, tl.Total_Amount, tl.Status,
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
                            Status = r["Status"].ToString()
                        });
            }
            return list;
        }

        public static void LogTransaction(int? orderId, int customerId, int productId,
                                          int userId, string transactionType,
                                          double quantityKg, double pricePerKg,
                                          double totalAmount, string status = "Completed")
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO TRANSACTION_LOG
                               (Order_Id, Customer_Id, Product_Id, User_Id, Transaction_Type,
                                Date, Quantity_Kg, Price_Per_Kg, Total_Amount, Status)
                               VALUES
                               (@oid, @cid, @pid, @uid, @ttype,
                                @date, @qty, @ppkg, @total, @status)";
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
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
