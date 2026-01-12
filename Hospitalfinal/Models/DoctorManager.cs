using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Hospital.Models
{

    public class DoctorManager
    {
        private List<Doctor> doctors;
        private List<Doctor> pendingDoctors; 
        private Mail mailService;
        private DataManager dataManager;


        public DoctorManager()
        {
            dataManager = new DataManager();
            doctors = dataManager.LoadDoctors();
            pendingDoctors = dataManager.LoadPendingDoctors();


            if (doctors.Count == 0)
            {
                doctors = new List<Doctor>
                {
                    new Doctor("Kenan", "Memmedov", "kenan@gmail.com", "kenan12345", 10, "Pediatriya"),
                    new Doctor("Leyla", "Huseynova", "leyla@gmail.com", "leyla9010", 7, "Travmatologiya"),
                    new Doctor("Murad", "Mirzeyev", "murad@gmail.com", "murad1224", 5, "Stamotologiya"),
                    new Doctor("Ismayil", "Muradov", "ismayil@gmail.com", "ismayil123", 12, "Pediatriya"),
                    new Doctor("Nezrin", "Memmedova", "nezrin@gmail.com", "nezrin0099", 9, "Travmatologiya"),
                    new Doctor("Nergiz", "Abiyeva", "nergiz@gmail.com", "nergiz1256", 7, "Stamotologiya"),
                    new Doctor("Fidan", "Ismayilova", "fidan@gmail.com", "fidan1488", 11, "Pediatriya"),
                    new Doctor("Uzeyir", "Balasov", "uzeyir@gmail.com", "uzeyir1929", 8, "Travmatologiya"),
                    new Doctor("Tural", "Huseynli", "tural@gmail.com", "tural1999", 9, "Stamotologiya"),
                    new Doctor("Heyder", "Eliyev", "heyder@gmail.com", "heyder12305", 5, "Pediatriya")
                };
                dataManager.SaveDoctors(doctors);
            }

            mailService = new Mail();
        }


        public bool RegisterDoctor(string name, string surname, string mail, string password, int workExperience, string department)
        {
            try
            {
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
                    string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password) ||
                    string.IsNullOrEmpty(department))
                {
                    throw new ArgumentException("Bütün məlumatlar doldurulmalıdı !");
                }


                if (name.Length < 3)
                {
                    throw new ArgumentException("Ad ən azı 3 hərf olmalıdı !");
                }

                if (surname.Length < 3)
                {
                    throw new ArgumentException("Soyad ən azı 3 hərf olmalıdı !");
                }


                if (!name.All(char.IsLetter))
                {
                    throw new ArgumentException("Adda yalnız hərflər ola bilər !");
                }

                if (!surname.All(char.IsLetter))
                {
                    throw new ArgumentException("Soyadda yalnız hərflər ola bilər !");
                }


                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(mail, emailPattern))
                {
                    throw new ArgumentException("Düzgün email  daxil edin !");
                }


                if (password.Length < 6)
                {
                    throw new ArgumentException("Şifrə ən azı 6 simvol olmalıdı !");
                }


                if (workExperience < 0)
                {
                    throw new ArgumentException("İş təcrübəsi mənfi ola bilməz!");
                }


                if (doctors.Any(d => d.Mail == mail) || pendingDoctors.Any(d => d.Mail == mail))
                {
                    throw new ArgumentException("Bu email artıq qeydiyyatdan keçib !");
                }

                Doctor newDoctor = new Doctor(name, surname, mail, password, workExperience, department);
                pendingDoctors.Add(newDoctor);


                dataManager.SavePendingDoctors(pendingDoctors);

                return true;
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


        private void SendAdminNotification(Doctor doctor)
        {
            try
            {
                mailService.SendEmail("admin@caspianhospital.com", "Admin",
                    doctor.GetFullName(), doctor.Department, "Admin təsdiqi gözlənilir");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }


        public bool ApproveDoctor(string doctorEmail)
        {
            try
            {
                Doctor doctor = pendingDoctors.FirstOrDefault(d => d.Mail == doctorEmail);
                if (doctor != null)
                {

                    doctors.Add(doctor);
                    pendingDoctors.Remove(doctor);


                    dataManager.SaveDoctors(doctors);
                    dataManager.SavePendingDoctors(pendingDoctors);


                    mailService.SendEmail(doctor.Mail, doctor.GetFullName(),
                        "Admin", doctor.Department, "Qeydiyyatınız təsdiqləndi");

                    Console.WriteLine("Həkim təsdiqləndi");
                    return true;
                }
                else
                {
                    throw new ArgumentException("Həkim tapılmadı !");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return false;
            }
        }


        public bool RejectDoctor(string doctorEmail)
        {
            try
            {
                Doctor doctor = pendingDoctors.FirstOrDefault(d => d.Mail == doctorEmail);
                if (doctor != null)
                {
                    pendingDoctors.Remove(doctor);


                    dataManager.SavePendingDoctors(pendingDoctors);


                    mailService.SendEmail(doctor.Mail, doctor.GetFullName(),
                        "Admin", doctor.Department, "Qeydiyyatınız ləğv edildi");

                    Console.WriteLine("Həkim ləğv edildi !");
                    return true;
                }
                else
                {
                    throw new ArgumentException("Həkim tapılmadı !");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return false;
            }
        }


        public List<Doctor> GetPendingDoctors()
        {
            return pendingDoctors;
        }


        public List<Doctor> GetApprovedDoctors()
        {
            return doctors;
        }


        public Doctor LoginDoctor(string mail, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password))
                {
                    throw new ArgumentException("Email və şifrə doldurulmalıdı !");
                }

                Doctor doctor = doctors.FirstOrDefault(d => d.Mail == mail && d.Password == password);

                if (doctor != null)
                {
                    Console.WriteLine($"Uğurla giriş edildi: Dr. {doctor.GetFullName()} - {doctor.Department}");
                    return doctor;
                }
                else
                {
                    throw new ArgumentException("Email və ya şifrə yanlışdı !");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return null;
            }
        }


        public string GetValidatedName()
        {
            while (true)
            {
                Console.Write("Ad: ");
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Ad boş ola bilməz! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (name.Length < 3)
                {
                    Console.WriteLine("Ad ən azı 3 hərf olmalıdır! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (!name.All(char.IsLetter))
                {
                    Console.WriteLine("Adda yalnız hərflər ola bilər! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return name;
            }
        }


        public string GetValidatedSurname()
        {
            while (true)
            {
                Console.Write("Soyad: ");
                string surname = Console.ReadLine();
                if (string.IsNullOrEmpty(surname))
                {
                    Console.WriteLine("Soyad boş ola bilməz! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (surname.Length < 3)
                {
                    Console.WriteLine("Soyad ən azı 3 hərf olmalıdır! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (!surname.All(char.IsLetter))
                {
                    Console.WriteLine("Soyadda yalnız hərflər ola bilər! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return surname;
            }
        }


        public string GetValidatedEmail()
        {
            while (true)
            {
                Console.Write("Email: ");
                string email = Console.ReadLine();
                if (string.IsNullOrEmpty(email))
                {
                    Console.WriteLine("Email boş ola bilməz! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }

                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(email, emailPattern))
                {
                    Console.WriteLine("Düzgün email daxil edin! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return email;
            }
        }


        public string GetValidatedPassword()
        {
            while (true)
            {
                Console.Write("Şifrə: ");
                string password = Console.ReadLine();
                if (string.IsNullOrEmpty(password) || password.Length < 6)
                {
                    Console.WriteLine("Şifrə ən azı 6 simvol olmalıdı! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return password;
            }
        }


        public int GetValidatedExperience()
        {
            while (true)
            {
                Console.Write("İş təcrübəsi (il): ");
                string experienceStr = Console.ReadLine();
                if (!int.TryParse(experienceStr, out int experience) || experience < 0)
                {
                    Console.WriteLine("Düzgün təcrübə məlumatı daxil edin! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return -1;
                    }
                    continue;
                }
                return experience;
            }
        }


        public string GetValidatedDepartment()
        {
            Console.WriteLine("Şöbə seçin:");
            var departments = Departament.Departaments;
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].Name}");
            }

            while (true)
            {
                Console.Write("Şöbə (1-3): ");
                string deptChoiceStr = Console.ReadLine();
                if (!int.TryParse(deptChoiceStr, out int deptChoice) || deptChoice < 1 || deptChoice > 3)
                {
                    Console.WriteLine("Düzgün şöbə seçimi edin! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return departments[deptChoice - 1].Name;
            }
        }


        public bool RegisterDoctorWithValidation()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=       DOCTOR SIGN UP           =");
            Console.WriteLine("=====================================");
            Console.WriteLine("Davam etmək üçün Enter basın");
            Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
            Console.WriteLine("=====================================");

            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Backspace)
            {
                return false;
            }

            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=       DOCTOR SIGN UP           =");
            Console.WriteLine("=====================================");

            string name = GetValidatedName();
            if (name == null) return false;

            string surname = GetValidatedSurname();
            if (surname == null) return false;

            string email = GetValidatedEmail();
            if (email == null) return false;

            string password = GetValidatedPassword();
            if (password == null) return false;

            int experience = GetValidatedExperience();
            if (experience == -1) return false;

            string department = GetValidatedDepartment();
            if (department == null) return false;

            return RegisterDoctor(name, surname, email, password, experience, department);
        }


        public Doctor LoginDoctorWithValidation()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("=        DOKTOR LOGIN              =");
                Console.WriteLine("=====================================");

                string email = GetValidatedEmail();
                string password = GetValidatedPassword();

                Doctor doctor = LoginDoctor(email, password);

                if (doctor != null)
                {
                    return doctor;
                }
                else
                {
                    Console.WriteLine("=====================================");
                    Console.WriteLine("1. Yenidən cəhd et");
                    Console.WriteLine("2. Əsas menyuya qayıt");
                    Console.Write("Seçim edin (1-2): ");

                    string choice = Console.ReadLine();
                    if (choice == "2")
                    {
                        return null;
                    }

                }
            }
        }
    }
}