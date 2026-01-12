using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Hospital.Models
{

    public class UserManager
    {
        private List<User> users;
        private DataManager dataManager;


        public UserManager()
        {
            dataManager = new DataManager();
            users = dataManager.LoadUsers();
        }


        public bool RegisterUser(string name, string surname, string mail, string phoneNumber, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
                    string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(password))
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
                    throw new ArgumentException("Düzgün email daxil edin !");
                }


                if (!phoneNumber.All(char.IsDigit))
                {
                    throw new ArgumentException("Telefon nömrəsində yalnız rəqəm ola bilər !");
                }


                if (phoneNumber.Length < 10)
                {
                    throw new ArgumentException("Telefon nömrəsi ən azı 10 rəqəm olmalıdı !");
                }


                if (password.Length < 6)
                {
                    throw new ArgumentException("Şifrə ən azı 6 simvol olmalıdı !");
                }


                if (users.Any(u => u.Mail == mail))
                {
                    throw new ArgumentException("Bu email artıq qeydiyyatdan keçib !");
                }

                User newUser = new User(name, surname, mail, phoneNumber, password);
                users.Add(newUser);


                dataManager.SaveUsers(users);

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


        public User LoginUser(string mail, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password))
                {
                    throw new ArgumentException("Email və şifrə doldurulmalıdı !");
                }

                User user = users.FirstOrDefault(u => u.Mail == mail && u.Password == password);

                if (user != null)
                {
                    Console.WriteLine($"Uğurla giriş edildi: {user.GetFullName()}");
                    return user;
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
                    Console.WriteLine("Ad ən azı 3 hərf olmalıdı! Yenidən daxil edin.");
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
                    Console.WriteLine("Soyad ən azı 3 hərf olmalıdı! Yenidən daxil edin.");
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


        public string GetValidatedPhone()
        {
            while (true)
            {
                Console.Write("Telefon: ");
                string phone = Console.ReadLine();
                if (string.IsNullOrEmpty(phone))
                {
                    Console.WriteLine("Telefon nömrəsi boş ola bilməz! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (!phone.All(char.IsDigit))
                {
                    Console.WriteLine("Telefon nömrəsində yalnız rəqəm ola bilər! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                if (phone.Length < 10)
                {
                    Console.WriteLine("Telefon nömrəsi ən azı 10 rəqəm olmalıdı! Yenidən daxil edin.");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }
                    continue;
                }
                return phone;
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


        public bool RegisterUserWithValidation()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("=        USER SIGN UP            =");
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
            Console.WriteLine("=        USER SIGN UP            =");
            Console.WriteLine("=====================================");

            string name = GetValidatedName();
            if (name == null) return false;

            string surname = GetValidatedSurname();
            if (surname == null) return false;

            string email = GetValidatedEmail();
            if (email == null) return false;

            string phone = GetValidatedPhone();
            if (phone == null) return false;

            string password = GetValidatedPassword();
            if (password == null) return false;

            return RegisterUser(name, surname, email, phone, password);
        }


        public User LoginUserWithValidation()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("=         USER LOGIN               =");
                Console.WriteLine("=====================================");
                Console.WriteLine("Davam etmək üçün Enter basın");
                Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");
                Console.WriteLine("=====================================");

                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace)
                {
                    return null;
                }

                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("=         USER LOGIN               =");
                Console.WriteLine("=====================================");

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Şifrə: ");
                string password = Console.ReadLine();

                User user = LoginUser(email, password);

                if (user != null)
                {
                    return user;
                }
                else
                {
                    Console.WriteLine("=====================================");
                    Console.WriteLine("Davam etmək üçün hər hansı düyməni basın");
                    Console.WriteLine("Backspace ilə geri qayıtmaq üçün basın");

                    ConsoleKeyInfo retryKey = Console.ReadKey(true);
                    if (retryKey.Key == ConsoleKey.Backspace)
                    {
                        return null;
                    }

                }
            }
        }
    }
}