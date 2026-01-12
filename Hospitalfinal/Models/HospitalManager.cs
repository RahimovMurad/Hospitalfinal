using System;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.Models
{

    public class HospitalManager
    {
        private UserManager userManager;
        private DoctorManager doctorManager;
        private HospitalAdmin admin;
        private Mail mailService;
        private User currentUser;
        private HospitalAdmin currentAdmin;
        private DataManager dataManager;


        public HospitalManager()
        {
            dataManager = new DataManager();
            userManager = new UserManager();
            doctorManager = new DoctorManager();
            admin = new HospitalAdmin();
            mailService = new Mail();
        }


        public void Run()
        {
            while (true)
            {
                int selectedOption = ShowMenu("    LUX HOSPITAL SYSTEM    ", new[] { "Admin Login", "User Login", "User Sign Up", "Doctor Sign Up", "Çıxış" });

                switch (selectedOption)
                {
                    case 1: AdminLogin(); break;
                    case 2: UserLogin(); break;
                    case 3: UserRegistration(); break;
                    case 4: DoctorRegistration(); break;
                    case 5: return;
                }
            }
        }


        private int ShowMenu(string title, string[] options)
        {
            int selectedOption = 1;
            bool optionSelected = false;

            while (!optionSelected)
            {
                Console.Clear();
                string[] header = { "=====================================", $"= {title} =", "=====================================" };
                for (int i = 0; i < header.Length; i++) Console.WriteLine(header[i]);

                for (int i = 0; i < options.Length; i++)
                {
                    string marker = (i + 1 == selectedOption) ? "→" : " ";
                    Console.WriteLine($"{marker} {i + 1}. {options[i]}");
                }

                Console.WriteLine("=====================================");
                Console.WriteLine("Enter ilə təsdiqləyin, Backspace ilə geri qayıdın");

                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOption = selectedOption > 1 ? selectedOption - 1 : options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedOption = selectedOption < options.Length ? selectedOption + 1 : 1;
                        break;
                    case ConsoleKey.Enter:
                        optionSelected = true;
                        break;
                    case ConsoleKey.Backspace:
                        return -1;
                }
            }
            return selectedOption;
        }


        private void AdminLogin()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("=         ADMIN LOGIN              =");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün Enter basın");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                Console.WriteLine("=====================================");

                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace) break;

                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("=         ADMIN LOGIN              =");
                Console.WriteLine("=====================================");

                Console.Write("Username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();

                if (admin.AdminLogin(username, password))
                {
                    currentAdmin = admin;
                    AdminMenu();
                    break;
                }
                else
                {
                    Console.WriteLine("Admin girişi uğursuz!");
                    Console.WriteLine("=====================================");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");

                    ConsoleKeyInfo retryKey = Console.ReadKey(true);
                    if (retryKey.Key == ConsoleKey.Backspace) break;
                }
            }
        }


        private void AdminMenu()
        {
            while (true)
            {
                int selectedOption = ShowMenu("ADMIN PANEL", new[] { "Gözləyən Həkimləri Gör", "Həkim Təsdiqlə", "Həkim Ləğv Et", "Çıxış" });

                switch (selectedOption)
                {
                    case 1: ViewPendingDoctors(); break;
                    case 2: ApproveDoctor(); break;
                    case 3: RejectDoctor(); break;
                    case 4: currentAdmin = null; return;
                    case -1: currentAdmin = null; return;
                }
            }
        }


        private void ViewPendingDoctors()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=      GÖZLƏYƏN HƏKİMLƏR          =");
            Console.WriteLine("=====================================");

            var pendingDoctors = doctorManager.GetPendingDoctors();
            if (pendingDoctors.Count == 0)
            {
                Console.WriteLine("Gözləyən həkim yoxdur !");
            }
            else
            {
                for (int i = 0; i < pendingDoctors.Count; i++)
                {
                    var doctor = pendingDoctors[i];
                    Console.WriteLine($"{i + 1}. Dr. {doctor.GetFullName()} - {doctor.Department} - {doctor.Mail}");
                }
            }
            Console.WriteLine("=====================================");
            Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
            Console.ReadKey();
        }


        private void ApproveDoctor()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=       HƏKİM TƏSDİQLƏ            =");
            Console.WriteLine("=====================================");

            var pendingDoctors = doctorManager.GetPendingDoctors();
            if (pendingDoctors.Count == 0)
            {
                Console.WriteLine("Gözləyən həkim yoxdur.");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace) return;
                return;
            }

            for (int i = 0; i < pendingDoctors.Count; i++)
            {
                var doctor = pendingDoctors[i];
                Console.WriteLine($"{i + 1}. Dr. {doctor.GetFullName()} - {doctor.Department} - {doctor.Mail}");
            }

            while (true)
            {
                Console.WriteLine("=====================================");
                Console.WriteLine("Təsdiqlənəcək həkimin nömrəsini daxil edin(Geri qayıtmaq üçün 'x' yazın):");


                string input = Console.ReadLine();
                if (input.ToLower() == "x")
                {
                    return;
                }

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= pendingDoctors.Count)
                {
                    var doctor = pendingDoctors[choice - 1];
                    doctorManager.ApproveDoctor(doctor.Mail);
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış nömrə seçdin! Yenidən cəhd et");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.ReadKey();
                    Console.Clear();


                    Console.WriteLine("=====================================");
                    Console.WriteLine("=        HƏKİM TƏSDİQLƏ            =");
                    Console.WriteLine("=====================================");

                    for (int i = 0; i < pendingDoctors.Count; i++)
                    {
                        var doctor = pendingDoctors[i];
                        Console.WriteLine($"{i + 1}. Dr. {doctor.GetFullName()} - {doctor.Department} - {doctor.Mail}");
                    }
                }
            }
            Console.WriteLine("=====================================");
            Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
            Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
            ConsoleKeyInfo continueKey = Console.ReadKey(true);
            if (continueKey.Key == ConsoleKey.Backspace) return;
        }


        private void RejectDoctor()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=        HƏKİM LƏĞV ET            =");
            Console.WriteLine("=====================================");

            var pendingDoctors = doctorManager.GetPendingDoctors();
            if (pendingDoctors.Count == 0)
            {
                Console.WriteLine("Gözləyən həkim yoxdur.");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace) return;
                return;
            }

            for (int i = 0; i < pendingDoctors.Count; i++)
            {
                var doctor = pendingDoctors[i];
                Console.WriteLine($"{i + 1}. Dr. {doctor.GetFullName()} - {doctor.Department} - {doctor.Mail}");
            }

            while (true)
            {
                Console.WriteLine("=====================================");
                Console.WriteLine("Ləğv Ediləcək həkimin nömrəsini daxil edin:");
                Console.WriteLine("Geri qayıtmaq üçün 'x' yazın");

                string input = Console.ReadLine();
                if (input.ToLower() == "x")
                {
                    return;
                }

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= pendingDoctors.Count)
                {
                    var doctor = pendingDoctors[choice - 1];
                    doctorManager.RejectDoctor(doctor.Mail);
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış nömrə seçdin! Yenidən cəhd et");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.ReadKey();
                    Console.Clear();


                    Console.WriteLine("=====================================");
                    Console.WriteLine("=        HƏKİM LƏĞV ET            =");
                    Console.WriteLine("=====================================");

                    for (int i = 0; i < pendingDoctors.Count; i++)
                    {
                        var doctor = pendingDoctors[i];
                        Console.WriteLine($"{i + 1}. Dr. {doctor.GetFullName()} - {doctor.Department} - {doctor.Mail}");
                    }
                }
            }
            Console.WriteLine("=====================================");
            Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
            Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
            ConsoleKeyInfo continueKey = Console.ReadKey(true);
            if (continueKey.Key == ConsoleKey.Backspace) return;
        }


        private void UserLogin()
        {
            currentUser = userManager.LoginUserWithValidation();
            if (currentUser != null)
            {
                UserMenu();
            }
        }


        private void UserMenu()
        {
            while (true)
            {
                int selectedOption = ShowMenu($"USER PANEL - {currentUser.GetFullName()}", new[] { "Şöbə Seç və Rezervasiya Et", "Çıxış" });

                switch (selectedOption)
                {
                    case 1: MakeReservation(); break;
                    case 2: currentUser = null; return;
                    case -1: currentUser = null; return;
                }
            }
        }


        private void MakeReservation()
        {

            var departments = Departament.Departaments;
            int selectedDeptOption = ShowSelectionMenu("REZERVASİYA", "Şöbə seçin:", departments.Select(d => d.Name).ToArray());
            if (selectedDeptOption == -1) return;

            string selectedDepartment = departments[selectedDeptOption - 1].Name;


            var doctors = doctorManager.GetApprovedDoctors().Where(d => d.Department == selectedDepartment).ToList();
            if (doctors.Count == 0)
            {
                Console.WriteLine("Bu şöbədə həkim yoxdur!");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                Console.ReadKey();
                return;
            }

            int selectedDoctorOption = ShowSelectionMenu("REZERVASİYA", $"Şöbə: {selectedDepartment}\nHəkim seçin:",
                doctors.Select(d => $"Dr. {d.GetFullName()} - {d.WorkExperience} il təcrübə").ToArray());
            if (selectedDoctorOption == -1) return;

            Doctor selectedDoctor = doctors[selectedDoctorOption - 1];


            string selectedTime = "";
            bool validTimeSelected = false;

            while (!validTimeSelected)
            {
                var timeSlots = selectedDoctor.ReceptionTime.TimeSlots;
                var availableSlots = timeSlots.Where(slot => !slot.Value).ToList();

                if (availableSlots.Count == 0)
                {
                    Console.WriteLine("Bütün vaxtlar rezerv olunub!");
                    Console.WriteLine("=====================================");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.ReadKey();
                    return;
                }

                int selectedTimeOption = ShowSelectionMenu("REZERVASİYA",
                    $"Şöbə: {selectedDepartment}\nHəkim: Dr. {selectedDoctor.GetFullName()}\nVaxt seçin:",
                    timeSlots.Select(slot => selectedDoctor.ReceptionTime.GetDisplayText(slot.Key)).ToArray());
                if (selectedTimeOption == -1) return;

                selectedTime = timeSlots.ElementAt(selectedTimeOption - 1).Key;

                if (!selectedDoctor.ReceptionTime.IsTimeSlotAvailable(selectedTime))
                {
                    Console.WriteLine("Bu vaxt artıq rezerv olunub! Başqa vaxt seçin.");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.ReadKey();
                    continue;
                }
                else
                {
                    validTimeSelected = true;
                }
            }


            int confirmOption = ShowSelectionMenu("REZERVASİYA",
                $"Rezervasiya məlumatları:\nHəkim: Dr. {selectedDoctor.GetFullName()}\nŞöbə: {selectedDepartment}\nVaxt: {selectedTime}\n=====================================\nTəsdiqləyirsiniz?",
                new[] { "Beli", "Xeyr" });

            if (confirmOption == 1)
            {

                selectedDoctor.ReceptionTime.ReserveTime(selectedTime, currentUser.Mail);


                var reservation = new Reservation(
                    currentUser.Mail, currentUser.GetFullName(),
                    selectedDoctor.Mail, selectedDoctor.GetFullName(),
                    selectedDepartment, selectedTime
                );

                var reservations = dataManager.LoadReservations();
                reservations.Add(reservation);
                dataManager.SaveReservations(reservations);
                dataManager.SaveDoctors(doctorManager.GetApprovedDoctors());


                if (mailService.SendEmail(currentUser.Mail, currentUser.GetFullName(),
                    selectedDoctor.GetFullName(), selectedDepartment, selectedTime))
                {
                    Console.WriteLine("Rezervasiya uğurla tamamlandı! Email göndərildi.");
                }
                else
                {
                    Console.WriteLine("Rezervasiya tamamlandı, email göndərilmədi.");
                }
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                Console.ReadKey();
            }
            else if (confirmOption == 2)
            {
                Console.WriteLine("Rezervasiya ləğv edildi.");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                Console.ReadKey();
            }
        }


        private int ShowSelectionMenu(string title, string header, string[] options)
        {
            int selectedOption = 1;
            bool optionSelected = false;

            while (!optionSelected)
            {
                Console.Clear();
                Console.WriteLine($"=== {title} ===");
                Console.WriteLine(header);

                for (int i = 0; i < options.Length; i++)
                {
                    string marker = (i + 1 == selectedOption) ? ">" : " ";
                    Console.WriteLine($"{marker} {i + 1}. {options[i]} {(i + 1 == selectedOption ? "<" : "")}");
                }

                Console.WriteLine("Enter ilə təsdiqləyin, Backspace ilə geri qayıdın");

                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOption = selectedOption > 1 ? selectedOption - 1 : options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedOption = selectedOption < options.Length ? selectedOption + 1 : 1;
                        break;
                    case ConsoleKey.Enter:
                        optionSelected = true;
                        break;
                    case ConsoleKey.Backspace:
                        return -1;
                }
            }
            return selectedOption;
        }


        private void UserRegistration()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=        USER SIGN UP            =");
            Console.WriteLine("=====================================");

            bool result = userManager.RegisterUserWithValidation();
            if (result)
            {
                Console.WriteLine("Qeydiyyat uğurla tamamlandı!");
                Console.WriteLine("=====================================");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");

                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace) return;
            }
        }


        private void DoctorRegistration()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=      DOCTOR SIGN UP            =");
            Console.WriteLine("=====================================");

            bool result = doctorManager.RegisterDoctorWithValidation();
            if (result)
            {
                Console.WriteLine("Qeydiyyat göndərildi! Admin təsdiqi gözlənilir.");
                Console.WriteLine("=====================================");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");

                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace) return;
            }
        }
    }
}