using Npgsql;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace WinFormsApp5
{
    public static class Db
    {
        private static readonly string ConnStr =
            "Host=localhost;Port=5432;Database=warehouse_db;Username=postgres;Password=123";

        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        public static User Authenticate(string username, string password)
        {
            string hash = HashPassword(password);
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT Id, Username, Role FROM Users WHERE Username=@u AND PasswordHash=@h", conn))
                {
                    cmd.Parameters.AddWithValue("u", username);
                    cmd.Parameters.AddWithValue("h", hash);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new User
                            {
                                Id = r.GetInt32(0),
                                Username = r.GetString(1),
                                Role = r.GetString(2)
                            };
                        }
                        return null;
                    }
                }
            }
        }

        public static List<Product> GetProducts()
        {
            var list = new List<Product>();
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT Id, Name, Category, Price, Quantity, Supplier, Contacts FROM Products ORDER BY Id", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Product
                        {
                            Id = r.GetInt32(0),
                            Name = r.GetString(1),
                            Category = r.IsDBNull(2) ? "" : r.GetString(2),
                            Price = r.GetDecimal(3),
                            Quantity = r.GetInt32(4),
                            Supplier = r.IsDBNull(5) ? "" : r.GetString(5),
                            Contacts = r.IsDBNull(6) ? "" : r.GetString(6)
                        });
                    }
                }
            }
            return list;
        }

        public static int AddProduct(Product p)
        {
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    @"INSERT INTO Products(Name,Category,Price,Quantity,Supplier,Contacts)
                      VALUES(@n,@c,@p,@q,@s,@k) RETURNING Id", conn))
                {
                    cmd.Parameters.AddWithValue("n", p.Name);
                    cmd.Parameters.AddWithValue("c", p.Category ?? "");
                    cmd.Parameters.AddWithValue("p", p.Price);
                    cmd.Parameters.AddWithValue("q", p.Quantity);
                    cmd.Parameters.AddWithValue("s", p.Supplier ?? "");
                    cmd.Parameters.AddWithValue("k", p.Contacts ?? "");
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateProduct(Product p)
        {
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    @"UPDATE Products SET Name=@n, Category=@c, Price=@p, Quantity=@q, Supplier=@s, Contacts=@k
                      WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("n", p.Name);
                    cmd.Parameters.AddWithValue("c", p.Category ?? "");
                    cmd.Parameters.AddWithValue("p", p.Price);
                    cmd.Parameters.AddWithValue("q", p.Quantity);
                    cmd.Parameters.AddWithValue("s", p.Supplier ?? "");
                    cmd.Parameters.AddWithValue("k", p.Contacts ?? "");
                    cmd.Parameters.AddWithValue("id", p.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteProduct(int id)
        {
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM Products WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DoOperation(int productId, string type, int qty, int userId, string comment = "")
        {
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    int delta = type == "IN" ? qty : -qty;

                    using (var cmd1 = new NpgsqlCommand(
                        "UPDATE Products SET Quantity = Quantity + @d WHERE Id=@id", conn, tran))
                    {
                        cmd1.Parameters.AddWithValue("d", delta);
                        cmd1.Parameters.AddWithValue("id", productId);
                        cmd1.ExecuteNonQuery();
                    }

                    using (var cmd2 = new NpgsqlCommand(
                        @"INSERT INTO Operations(ProductId, UserId, Type, Quantity, Comment)
                          VALUES(@pid, @uid, @t, @q, @c)", conn, tran))
                    {
                        cmd2.Parameters.AddWithValue("pid", productId);
                        cmd2.Parameters.AddWithValue("uid", userId);
                        cmd2.Parameters.AddWithValue("t", type);
                        cmd2.Parameters.AddWithValue("q", qty);
                        cmd2.Parameters.AddWithValue("c", comment ?? "");
                        cmd2.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
            }
        }

        public static void WriteLog(int? userId, string username, string level, string action, string details)
        {
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    @"INSERT INTO Logs(UserId, Username, Level, Action, Details)
                      VALUES(@uid, @u, @l, @a, @d)", conn))
                {
                    cmd.Parameters.AddWithValue("uid", (object)userId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("u", username ?? "");
                    cmd.Parameters.AddWithValue("l", level);
                    cmd.Parameters.AddWithValue("a", action);
                    cmd.Parameters.AddWithValue("d", details ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<LogEntry> GetLogs(int? filterUserId = null)
        {
            var list = new List<LogEntry>();
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                string sql = "SELECT Time, Username, Level, Action, Details FROM Logs";
                if (filterUserId.HasValue)
                    sql += " WHERE UserId=@uid";
                sql += " ORDER BY Time DESC, Id DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (filterUserId.HasValue)
                        cmd.Parameters.AddWithValue("uid", filterUserId.Value);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new LogEntry
                            {
                                Time = r.GetDateTime(0).ToString("dd.MM HH:mm"),
                                Username = r.IsDBNull(1) ? "" : r.GetString(1),
                                Level = r.IsDBNull(2) ? "" : r.GetString(2),
                                Action = r.IsDBNull(3) ? "" : r.GetString(3),
                                Details = r.IsDBNull(4) ? "" : r.GetString(4)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static List<User> GetUsers()
        {
            var list = new List<User>();
            using (var conn = new NpgsqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT Id, Username, Role FROM Users ORDER BY Username", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new User
                        {
                            Id = r.GetInt32(0),
                            Username = r.GetString(1),
                            Role = r.GetString(2)
                        });
                    }
                }
            }
            return list;
        }
    }
}