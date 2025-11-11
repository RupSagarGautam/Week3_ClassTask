using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
       
            string username = null;
            Console.WriteLine(username == null ? "Username not available" : username);
            Console.WriteLine(username ?? "Username not available");
            username ??= "GuestUser";
            Console.WriteLine("Updated username: " + username);
        }
    }
}
