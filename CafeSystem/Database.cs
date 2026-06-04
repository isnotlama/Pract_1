using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeSystem
{
    public class Database
    {
        private string connectionString = "Server=localhost;Database=cafe;Uid=root;Pwd=root;Port=3306;";

        public List<MenuItem> GetMenu()
        {
            var list = new List<MenuItem>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT id, category, name, quantity, price FROM menu";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuItem
                        {
                            Id = reader.GetInt32("id"),
                            Category = reader.GetString("category"),
                            Name = reader.GetString("name"),
                            Quantity = reader.GetInt32("quantity"),
                            Price = reader.GetDecimal("price")
                        });
                    }
                }
            }
            return list;
        }

        public void AddMenuItem(string category, string name, int quantity, decimal price)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO menu(category,name,quantity,price) VALUES(@c,@n,@q,@p)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@c", category);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@q", quantity);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateMenuItem(int id, string category, string name, int quantity, decimal price)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE menu SET category=@c, name=@n, quantity=@q, price=@p WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@c", category);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@q", quantity);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMenuItem(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM menu WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void CreateOrder(Dictionary<int, int> menuIdToQuantity)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0m;
                        foreach (var kv in menuIdToQuantity)
                        {
                            int menuId = kv.Key;
                            int qty = kv.Value;
                            string qPrice = "SELECT price, quantity FROM menu WHERE id=@id FOR UPDATE";
                            using (var cmdP = new MySqlCommand(qPrice, conn, tran))
                            {
                                cmdP.Parameters.AddWithValue("@id", menuId);
                                using (var r = cmdP.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        decimal price = r.GetDecimal("price");
                                        int available = r.GetInt32("quantity");
                                        if (available < qty)
                                            throw new Exception($"Недостатньо товару (id={menuId}). Доступно: {available}, запитано: {qty}");
                                        total += price * qty;
                                    }
                                    else
                                    {
                                        throw new Exception($"Позиція з id={menuId} не знайдена.");
                                    }
                                }
                            }
                        }

                        string insertOrder = "INSERT INTO orders (total) VALUES (@total)";
                        long orderId;
                        using (var cmdO = new MySqlCommand(insertOrder, conn, tran))
                        {
                            cmdO.Parameters.AddWithValue("@total", total);
                            cmdO.ExecuteNonQuery();
                            orderId = cmdO.LastInsertedId;
                        }

                        foreach (var kv in menuIdToQuantity)
                        {
                            int menuId = kv.Key;
                            int qty = kv.Value;

                            decimal price;
                            using (var cmdP = new MySqlCommand("SELECT price FROM menu WHERE id=@id", conn, tran))
                            {
                                cmdP.Parameters.AddWithValue("@id", menuId);
                                price = Convert.ToDecimal(cmdP.ExecuteScalar());
                            }

                            using (var cmdI = new MySqlCommand("INSERT INTO order_items (order_id, menu_id, quantity, price) VALUES (@oid,@mid,@q,@p)", conn, tran))
                            {
                                cmdI.Parameters.AddWithValue("@oid", orderId);
                                cmdI.Parameters.AddWithValue("@mid", menuId);
                                cmdI.Parameters.AddWithValue("@q", qty);
                                cmdI.Parameters.AddWithValue("@p", price);
                                cmdI.ExecuteNonQuery();
                            }

                            using (var cmdU = new MySqlCommand("UPDATE menu SET quantity = quantity - @q WHERE id=@id", conn, tran))
                            {
                                cmdU.Parameters.AddWithValue("@q", qty);
                                cmdU.Parameters.AddWithValue("@id", menuId);
                                cmdU.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
