using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace JoshuaKearney.Website.Controllers {

    public class ContactController : Controller {

        public ActionResult Index() {
            return this.View();
        }

        public string Submit(string from, string subject, string message) {
            SmtpClient client = new SmtpClient();
            client.Port = 587;
            client.Host = "smtp.gmail.com";
            client.EnableSsl = true;
            client.Timeout = 10000;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("joshwkearney@gmail.com", "rvdyidnncaiqchch");

            string fullMessage = "From: " + from + "\n\n" + message;

            MailMessage mm = new MailMessage(from, "joshwkearney@outlook.com", subject, fullMessage);
            mm.BodyEncoding = UTF8Encoding.UTF8;
            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

            client.Send(mm);

            return JsonConvert.SerializeObject(new {
                success = true
            });
        }

        [ActionName("Thank-You")]
        public ActionResult ThankYou() {
            return this.View();
        }
    }
}