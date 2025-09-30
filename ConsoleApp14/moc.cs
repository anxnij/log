using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public class moc : Iusers
    {
    public string tempLogin;
    public string tempPassword;
    public List<ClassUsers> dbUsers { get; private set; } = new List<ClassUsers>();
        public bool Reg(ClassUsers clus)
        {
            dbUsers.Add(clus);
            return true;
        }
        public bool findUser(ClassUsers user) 
        {
        return user.Login == tempLogin && user.Password == tempPassword;
        }
        public bool Vhod(string login, string password)
        {
        tempLogin = login;
        tempPassword = password;
        return dbUsers.Exists(findUser);
        }
    }

