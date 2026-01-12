using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Models
{
    public class HospitalAdmin
    {
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "admin";

        public HospitalAdmin(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public HospitalAdmin()
        {
        }

        public bool AdminLogin(string inputUsername, string inputPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(inputUsername) || string.IsNullOrEmpty(inputPassword))
                {
                    throw new ArgumentException("Username və Password boş ola bilməz!");
                }

                return Username.ToLower() == inputUsername.ToLower() && Password.ToLower() == inputPassword.ToLower();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return false;
            }
        }
    }
}