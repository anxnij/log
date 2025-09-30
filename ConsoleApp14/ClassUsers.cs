using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public class ClassUsers
    {
        public int UserID;
        public string Name;
        public string Password;
        public string Email;
        public string Login;

        public ClassUsers() {}

        public ClassUsers(string login, string email, string password, string name) 
        {
            this.Login = login;
            this.Email = email;
            this.Password = password;
            this.Name = name;

        }
    }

