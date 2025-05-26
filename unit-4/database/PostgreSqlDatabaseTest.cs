using System.Data;
using Npgsql;

namespace PostgreSqlDatabaseTest {
    class PsqlDatabase {
        NpgsqlConnection conn;
        NpgsqlCommand command;
     
        void CreateConnection() {
            string constr = "Host=localhost;Username=postgres;Password=postgres;Database=test";
            conn = new NpgsqlConnection(constr);
            conn.Open();
        }
        
        void InsertUpdateDelete(string sql, params NpgsqlParameter[] parameters) {
            command = new NpgsqlCommand(sql, conn);
            command.Parameters.AddRange(parameters);
            command.ExecuteNonQuery();
            Console.WriteLine("Operation Performed Successfully!");
        }
        
        void SelectRecords(string sql) {
            command = new NpgsqlCommand(sql, conn);
            using var reader = command.ExecuteReader();
            
            if (reader.HasRows) 
            {
                Console.WriteLine("Sid\t Name\t Address");
                while (reader.Read()) 
                {
                    Console.WriteLine($"{reader["sid"]}\t{reader["name"]}\t{reader["address"]}");
                }
            }
        }
  
        public static void Invoke() {
            PsqlDatabase psql = new PsqlDatabase();
            try 
            {
                psql.CreateConnection();
                while (true) 
                {
                    Console.WriteLine("1.Insert\t 2.Update\t 3.Delete\t 4.Select\t 5.Exit");
                    Console.WriteLine("Enter your choice: ");
                    if (!int.TryParse(Console.ReadLine(), out int n)) 
                    {
                        Console.WriteLine("Invalid input. Please enter a number.");
                        continue;
                    }

                    if (n == 5) break;

                    string sql = "";
                    switch (n) 
                    {
                        case 1:
                            Console.WriteLine("Enter Name of Student: ");
                            string nm = Console.ReadLine();
                            Console.WriteLine("Enter Address of Student: ");
                            string addr = Console.ReadLine();
                            sql = "INSERT INTO students (name, address) VALUES (@name, @address)";
                            psql.InsertUpdateDelete(sql, 
                                new NpgsqlParameter("@name", nm),
                                new NpgsqlParameter("@address", addr));
                            break;
                        case 2:
                            Console.WriteLine("Enter id to be updated");
                            if (!int.TryParse(Console.ReadLine(), out int id)) 
                            {
                                Console.WriteLine("Invalid ID");
                                break;
                            }
                            Console.WriteLine("Enter Name of Student: ");
                            nm = Console.ReadLine();
                            Console.WriteLine("Enter Address of Student: ");
                            addr = Console.ReadLine();
                            sql = "UPDATE students SET name=@name, address=@address WHERE sid=@id";
                            psql.InsertUpdateDelete(sql,
                                new NpgsqlParameter("@name", nm),
                                new NpgsqlParameter("@address", addr),
                                new NpgsqlParameter("@id", id));
                            break;
                        case 3:
                            Console.WriteLine("Enter id to be deleted");
                            if (!int.TryParse(Console.ReadLine(), out id)) 
                            {
                                Console.WriteLine("Invalid ID");
                                break;
                            }
                            sql = "DELETE FROM students WHERE sid=@id";
                            psql.InsertUpdateDelete(sql, new NpgsqlParameter("@id", id));
                            break;
                        case 4:
                            sql = "SELECT * FROM students";
                            psql.SelectRecords(sql);
                            break;
                        default:
                            Console.WriteLine("Wrong Choice");
                            break;
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally {
                if (psql.conn != null && psql.conn.State == ConnectionState.Open)
                    psql.conn.Close();
            }
        }
    }
}
