using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class stub : Iusers
{
    public bool Reg(ClassUsers clus)
    {
      return true;
    }

    public bool Vhod(string login, string password)
    {
       return login == null && password == null;
    }
}
