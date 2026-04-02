using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace full_project_drivers.global
{
    internal class global
    {

        public static int userID,personUserId;
        public static string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\YourSoftware";

        public static string hash(string message)
        {

            using (SHA256 sha256 = SHA256.Create())
            {

                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(message));



                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }

        }

    }
}
