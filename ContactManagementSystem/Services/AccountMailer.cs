using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Hosting;

namespace ContactManagementSystem.Services
{
    /// <summary>
    /// Sends the account emails. The mail login comes from AppSecrets.config, which is never committed.
    /// Without a mail login, the emails are saved as files in App_Data/Mail so the app also works on a new computer.
    /// </summary>
    public class AccountMailer
    {
        public void SendVerificationLink(string emailAddress, string link)
        {
            var from = new MailAddress(Setting("Mail:From"), Setting("Mail:FromName"));
            var safeLink = HttpUtility.HtmlAttributeEncode(link);

            using (var message = new MailMessage(from, new MailAddress(emailAddress)))
            using (var client = CreateClient())
            {
                message.Subject = "Your account is successfully created!";
                message.IsBodyHtml = true;
                message.Body = "<p>We are excited to tell you that your account is successfully created. " +
                    "Please open the link below and press the button to activate your account.</p>" +
                    "<p><a href=\"" + safeLink + "\">" + safeLink + "</a></p>";
                client.Send(message);
            }
        }

        private static SmtpClient CreateClient()
        {
            var user = Setting("Mail:User");
            if (string.IsNullOrEmpty(user))
            {
                var folder = HostingEnvironment.MapPath("~/App_Data/Mail");
                Directory.CreateDirectory(folder);
                return new SmtpClient
                {
                    DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                    PickupDirectoryLocation = folder
                };
            }

            return new SmtpClient(Setting("Mail:Host"), int.Parse(Setting("Mail:Port")))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(user, Setting("Mail:Password"))
            };
        }

        private static string Setting(string name)
        {
            return ConfigurationManager.AppSettings[name];
        }
    }
}
