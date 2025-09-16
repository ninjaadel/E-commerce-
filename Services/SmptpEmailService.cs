using System.Net;
using System.Net.Mail;

namespace dotnet_store.Models.Account;

public interface IEmailService
{
    Task SendEmailAsync(string email, string subject, string message);
}

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    
    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        Console.WriteLine("=== EMAIL GÖNDERİM DENEMESİ ===");
        Console.WriteLine($"Alıcı: {email}");
        Console.WriteLine($"Konu: {subject}");
        Console.WriteLine($"Mesaj: {message}");
        
        try
        {
            var host = _configuration["Email:Host"] ?? "smtp.gmail.com";
            var username = _configuration["Email:Username"];
            var password = _configuration["Email:Password"];
            var from = _configuration["Email:From"] ?? username ?? "noreply@example.com";
            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("⚠️  Email ayarları yapılandırılmamış!");
                Console.WriteLine("appsettings.json'da Email:Username ve Email:Password ayarlarını yapılandırın");
                Console.WriteLine("Şimdilik sadece console'a yazdırılıyor...");
                Console.WriteLine("===================================");
                return;
            }
            
            using (var client = new SmtpClient(host))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(username, password);
                client.EnableSsl = true;
                client.Port = 587;
                
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(from),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(email);
                
                await client.SendMailAsync(mailMessage);
                Console.WriteLine("✅ Email başarıyla gönderildi!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Email gönderim hatası: {ex.Message}");
            Console.WriteLine($"Hata detayı: {ex}");
        }
        
        Console.WriteLine("===================================");
    }
}
