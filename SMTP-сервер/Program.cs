using System;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

class Program
{
    // --- Настройки SMTP ---
    const string SmtpServer = "smtp.yandex.ru";   // адрес SMTP-сервера
    const int SmtpPort = 587;                  // 587 для TLS, 465 для SSL
    const string EmailFrom = "а вот это секретик";
    const string EmailPassword = "это тоже секретик";
    const string EmailTo = "вы не поверите, но это тоже секретик";

    const string Subject = "Тестовое письмо с вложением (C#)";
    const string BodyText = "Это текстовое содержимое письма.\nОтправлено скриптом C#.";
    const string BodyHtml = @"<html>
  <body>
    <h2>Тестовое письмо</h2>
    <p>Это <b>HTML-версия</b> письма.</p>
    <p>Отправлено скриптом <i>C#</i>.</p>
  </body>
</html>";

    const string AttachmentPath = "document.pdf";     // путь к вкладываемому файлу

    static void Main()
    {
        try
        {
            // --- Формирование письма ---
            var mail = new MailMessage
            {
                From = new MailAddress(EmailFrom),
                Subject = Subject,
                Body = BodyText,
                IsBodyHtml = false
            };
            mail.To.Add(EmailTo);

            // HTML-версия письма
            var htmlView = AlternateView.CreateAlternateViewFromString(
                BodyHtml, null, MediaTypeNames.Text.Html);
            mail.AlternateViews.Add(htmlView);

            // --- Вложение файла ---
            if (System.IO.File.Exists(AttachmentPath))
            {
                var attachment = new Attachment(AttachmentPath, MediaTypeNames.Application.Octet);
                mail.Attachments.Add(attachment);
            }
            else
            {
                Console.WriteLine($"Файл не найден: {AttachmentPath}");
            }

            // --- Отправка ---
            using var client = new SmtpClient(SmtpServer, SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(EmailFrom, EmailPassword)
            };

            client.Send(mail);
            Console.WriteLine($"Письмо успешно отправлено на {EmailTo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при отправке письма: " + ex.Message);
        }
    }
}