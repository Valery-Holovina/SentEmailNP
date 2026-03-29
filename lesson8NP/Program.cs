using System.Net;
using System.Net.Mail;

public class Program
{
    public static void Main(string[] args)
    {
        string smtp_server = "smtp.gmail.com";
        int smtp_port = 587;
        string smtp_user = "leravalery.holovina01@gmail.com"; //admin
        string smtp_pass = "abcd hsjsk lslsl sksk"; // in mail , manage account -> security and sign in -> 2step veriffication -> search for app passwords -> copy password

        SmtpClient smtpClient = new SmtpClient(smtp_server){
            Port = smtp_port,
            Credentials = new NetworkCredential(smtp_user, smtp_pass),
            EnableSsl = true
        };

        MailMessage message = new MailMessage
        {
          From = new MailAddress("leravalery.holovina01@gmail.com"),  // admin
          Subject = "Test message",
          Body = "<h1>Hello, Valery</h1>",
          IsBodyHtml = true
        };

        message.To.Add("leravaleriia.holovina01@gmail.com"); // reciever
        try
        {
            smtpClient.Send(message);
            System.Console.WriteLine("The message was sent");
        }
        catch (Exception ex)
        {
            
            System.Console.WriteLine(ex.Message);
        }

    }
}