// using System;
// using System.Data;
// using MySql.Data.MySqlClient;

// namespace MySqlDatabaseTest {
//     class Program {
//         MySqlConnection conn;
//         MySqlCommand command;
     
//         void CreateConnection()
//         {
//             string constr = "SERVER=localhost; DATABASE=dbtest; UID=root; PASSWORD=;";
//             conn = new MySqlConnection(constr);
//             conn.Open();
//         }
        
//         void InsertUpdateDelete(string sql, params MySqlParameter[] parameters)
//         {
//             command = new MySqlCommand(sql, conn);
//             command.Parameters.AddRange(parameters);
//             command.ExecuteNonQuery();
//             Console.WriteLine("Operation Performed Successfully !");
//         }
        
//         void SelectRecords(string sql) {
//             command = new MySqlCommand(sql, conn);
//             MySqlDataAdapter adapter = new MySqlDataAdapter(command);
//             DataTable dt = new DataTable();
//             adapter.Fill(dt);

//             if (dt.Rows.Count != 0) {
//                 Console.WriteLine("Sid\t Name\t Address");
//                 for (int i = 0; i < dt.Rows.Count;i++) {
//                     string sid = dt.Rows[i]["sid"].ToString();
//                     string name = dt.Rows[i]["name"].ToString();
//                     string address = dt.Rows[i]["address"].ToString();
//                     Console.WriteLine(sid+"\t"+name+"\t"+address);
//                 }
//             }
//         }
  
//         static void invoke() {
//             Program obj = new Program();
//             try {
//                 obj.CreateConnection();
//                 while (true) {
//                     Console.WriteLine("1.Insert\t 2.Update\t 3.Delete\t 4.Select\t 5.Exit");
//                     Console.WriteLine("Enter your choice: ");
//                     if (!int.TryParse(Console.ReadLine(), out int n)) {
//                         Console.WriteLine("Invalid input. Please enter a number.");
//                         continue;
//                     }

//                     if (n == 5) break;

//                     string sql = "";
//                     switch (n) {
//                         case 1:
//                             Console.WriteLine("Enter Name of Student: ");
//                             string nm = Console.ReadLine();
//                             Console.WriteLine("Enter Address of Student: ");
//                             string add = Console.ReadLine();
//                             sql = "INSERT INTO tblStudent (name,address) VALUES(@name,@address)";
//                             obj.InsertUpdateDelete(sql, 
//                                 new MySqlParameter("@name", nm),
//                                 new MySqlParameter("@address", add));
//                             break;
//                         case 2:
//                             Console.WriteLine("Enter id to be updated");
//                             if (!int.TryParse(Console.ReadLine(), out int id)) {
//                                 Console.WriteLine("Invalid ID");
//                                 break;
//                             }
//                             Console.WriteLine("Enter Name of Student: ");
//                             nm = Console.ReadLine();
//                             Console.WriteLine("Enter Address of Student: ");
//                             add = Console.ReadLine();
//                             sql = "UPDATE tblStudent SET name=@name, address=@address WHERE sid=@id";
//                             obj.InsertUpdateDelete(sql,
//                                 new MySqlParameter("@name", nm),
//                                 new MySqlParameter("@address", add),
//                                 new MySqlParameter("@id", id));
//                             break;
//                         case 3:
//                             Console.WriteLine("Enter id to be deleted");
//                             if (!int.TryParse(Console.ReadLine(), out id)) {
//                                 Console.WriteLine("Invalid ID");
//                                 break;
//                             }
//                             sql = "DELETE FROM tblStudent WHERE sid=@id";
//                             obj.InsertUpdateDelete(sql, new MySqlParameter("@id", id));
//                             break;
//                         case 4:
//                             sql = "SELECT * FROM tblStudent";
//                             obj.SelectRecords(sql);
//                             break;
//                         default:
//                             Console.WriteLine("Wrong Choice");
//                             break;
//                     }
//                 }
//             }
//             catch (Exception ex) {
//                 Console.WriteLine($"Error: {ex.Message}");
//             }
//             finally {
//                 if (obj.conn != null && obj.conn.State == ConnectionState.Open)
//                     obj.conn.Close();
//             }
//         }
//     }
// }
