using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Hospital.Models
{

    public class DataManager
    {
        private static readonly string UsersFile = "users.json";
        private static readonly string DoctorsFile = "doctors.json";
        private static readonly string PendingDoctorsFile = "pending_doctors.json";
        private static readonly string ReservationsFile = "reservations.json";

        public DataManager()
        {

        }

        public void SaveUsers(List<User> users)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFile, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        public List<User> LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFile))
                {
                    string jsonString = File.ReadAllText(UsersFile);
                    return JsonSerializer.Deserialize<List<User>>(jsonString) ?? new List<User>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            return new List<User>();
        }


        public void SaveDoctors(List<Doctor> doctors)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(doctors, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DoctorsFile, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        public List<Doctor> LoadDoctors()
        {
            try
            {
                if (File.Exists(DoctorsFile))
                {
                    string jsonString = File.ReadAllText(DoctorsFile);
                    return JsonSerializer.Deserialize<List<Doctor>>(jsonString) ?? new List<Doctor>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            return new List<Doctor>();
        }


        public void SavePendingDoctors(List<Doctor> pendingDoctors)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(pendingDoctors, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(PendingDoctorsFile, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        public List<Doctor> LoadPendingDoctors()
        {
            try
            {
                if (File.Exists(PendingDoctorsFile))
                {
                    string jsonString = File.ReadAllText(PendingDoctorsFile);
                    return JsonSerializer.Deserialize<List<Doctor>>(jsonString) ?? new List<Doctor>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            return new List<Doctor>();
        }


        public void SaveReservations(List<Reservation> reservations)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(reservations, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ReservationsFile, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        public List<Reservation> LoadReservations()
        {
            try
            {
                if (File.Exists(ReservationsFile))
                {
                    string jsonString = File.ReadAllText(ReservationsFile);
                    return JsonSerializer.Deserialize<List<Reservation>>(jsonString) ?? new List<Reservation>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            return new List<Reservation>();
        }
    }
}