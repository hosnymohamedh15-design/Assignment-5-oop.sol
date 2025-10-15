using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_oop
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "hosny";
        private string storedPassword = "1234";
        private string storedRole = "owza";

        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }

    }
}
