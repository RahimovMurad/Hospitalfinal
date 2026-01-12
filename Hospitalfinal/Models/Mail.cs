using System;
using System.Net.Mail;
using System.Net;

namespace Hospital.Models
{

    public class Mail
    {

        public bool SendEmail(string userEmail, string userName, string doctorName, string department, string timeSlot)
        {
            try  
            {
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential("idareetmeportali@gmail.com", "jkes fcld rnzi tsdf");
                    smtp.EnableSsl = true;

                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("rehimovmurad786@gmail.com");
                    mail.To.Add(userEmail);
                    mail.Subject = "Rezervasiya Təsdiqi - LUX Hospital";
                    mail.Body = $"Salam {userName}, rezervasiyanız təsdiqlənib.\n\n" +
                               $"Həkim: Dr. {doctorName}\n" +
                               $"Şöbə: {department}\n" +
                               $"Vaxt: {timeSlot}\n\n" +
                               $"Hörmətlə,\n" +
                               $"Caspian Hospital\n\n" +
                               $"Əlaqə:\n" +
                               $"Ünvan: Bakı şəhəri, Nəsimi rayonu\n" +
                               $"Telefon: +994 12 123 45 67\n" +
                               $"Email: idareetmeportali@gmail.com";

                    smtp.Send(mail);
                    Console.WriteLine($"Email göndərildi: {userEmail}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                return false;
            }
        }
    }
}