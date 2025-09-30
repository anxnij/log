using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Users : Iusers
    {
        public int result;
        private static string ConnectionString = @"DESKTOP-GA8U1F2\\SQLEXPRESS; Database=logir; Integrated Security=True;";
        public bool Vhod(string login, string password)
        {
            using (SqlConnection Connection = new SqlConnection(ConnectionString))
            {
                Connection.Open();
                string query = "Select Count (*) From Users where Logins=@login and Passwords=@password";
                using (SqlCommand Command = new SqlCommand(query, Connection))
                {
                    Command.Parameters.AddWithValue("@passwords", password);
                    Command.Parameters.AddWithValue("@logins", login);
                    int counter = (int) Command.ExecuteScalar();
                    bool checkVhod = counter>0;
                    Log($"Логин: {login}, успешно {checkVhod}");
                    return checkVhod;
                }
                
            }
        }
        private void Log(string message) 
        {
            string FilePath = "data.txt";
            using (StreamWriter Writer = new StreamWriter(FilePath, false)) 
            {
                Writer.WriteLine(message);
            }
        }

        public bool Reg(ClassUsers clus)
        {
            using (SqlConnection Connection = new SqlConnection(ConnectionString)) 
            {
                Connection.Open();
                string query = "Insert into Users (Username, Passwords, Logins, Email) Values (@username, @passwords, @logins, @email)";
                using (SqlCommand Command = new SqlCommand(query, Connection)) 
                {
                    Command.Parameters.AddWithValue("@username", clus.Name);
                    Command.Parameters.AddWithValue("@passwords", clus.Password);
                    Command.Parameters.AddWithValue("@logins", clus.Login);
                    Command.Parameters.AddWithValue("@email", clus.Email);
                    int result = Command.ExecuteNonQuery();
                    Log($"Пользователь добавлен, {clus.Name}, {clus.Login}, {clus.Email}");
                    return result>0;
                }
                
            }
        }
    }
}
