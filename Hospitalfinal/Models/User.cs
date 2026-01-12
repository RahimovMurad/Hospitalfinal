using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Hospital.Models
{

    public class User
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Mail { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }


        public User() { }


        public User(string? name, string? surname, string? mail, string? phoneNumber, string password)
        {
            Name = name;
            Surname = surname;
            Mail = mail;
            PhoneNumber = phoneNumber;
            Password = password;
        }


        public string GetFullName()
        {
            return $"{Name} {Surname}";
        }
    }
}