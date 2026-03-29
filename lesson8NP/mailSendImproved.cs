// using System;
// using System.Net;
// using System.Net.Mail;

// public class Program2
// {
//     public static void Main(string[] args)
//     {
//         Console.Write("Enter your Gmail: ");
//         string smtp_user = Console.ReadLine();

//         Console.Write("Enter your App Password: ");
//         string smtp_pass = Console.ReadLine();

//         Console.Write("Enter receiver email: ");
//         string receiver = Console.ReadLine();

//         Console.Write("Enter subject: ");
//         string subject = Console.ReadLine();

//         Console.Write("Enter message: ");
//         string body = Console.ReadLine();

//         string smtp_server = "smtp.gmail.com";
//         int smtp_port = 587;

//         SmtpClient smtpClient = new SmtpClient(smtp_server)
//         {
//             Port = smtp_port,
//             Credentials = new NetworkCredential(smtp_user, smtp_pass),
//             EnableSsl = true
//         };

//         MailMessage message = new MailMessage
//         {
//             From = new MailAddress(smtp_user),
//             Subject = subject,
//             Body = body,
//             IsBodyHtml = true
//         };

//         message.To.Add(receiver);

//         try
//         {
//             smtpClient.Send(message);
//             Console.WriteLine("Message sent!");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Error:");
//             Console.WriteLine(ex.ToString());
//         }
//     }
// }