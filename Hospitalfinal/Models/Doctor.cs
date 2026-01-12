using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;


namespace Hospital.Models
{

    public class Doctor
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Mail { get; set; }
        public string Password { get; set; }
        public int WorkExperience { get; set; }
        public string Department { get; set; }
        public ReceptionTime ReceptionTime { get; set; }


        public Doctor()
        {
            ReceptionTime = new ReceptionTime();
        }


        public Doctor(string? name, string? surname, string? mail, string password, int workExperience, string department)
        {
            Name = name;
            Surname = surname;
            Mail = mail;
            Password = password;
            WorkExperience = workExperience;
            Department = department;
            ReceptionTime = new ReceptionTime();
        }


        public string GetFullName()
        {
            return $"{Name} {Surname}";
        }
    }
}