using System;

namespace Hospital.Models
{

    public class Reservation
    {
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public string DoctorEmail { get; set; }
        public string DoctorName { get; set; }
        public string Department { get; set; }
        public string TimeSlot { get; set; }


        public Reservation()
        {
        }


        public Reservation(string userEmail, string userName, string doctorEmail, string doctorName, string department, string timeSlot)
        {
            UserEmail = userEmail;
            UserName = userName;
            DoctorEmail = doctorEmail;
            DoctorName = doctorName;
            Department = department;
            TimeSlot = timeSlot;
        }
    }
}