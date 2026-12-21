using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;//
using System.Net;//
using System.Web;
using System.Web.Mvc;

namespace A101_WEB.Controllers
{
    public class MailController : Controller
    {
        private static string MailSifresi()
        {
            string sifre = Environment.GetEnvironmentVariable("A101_MAIL_PASSWORD");
            if (string.IsNullOrEmpty(sifre))
            {
                sifre = ConfigurationManager.AppSettings["MailPassword"];
            }
            return sifre;
        }

        private static string MailAdresi()
        {
            string adres = Environment.GetEnvironmentVariable("A101_MAIL_ADDRESS");
            if (string.IsNullOrEmpty(adres))
            {
                adres = ConfigurationManager.AppSettings["MailAddress"];
            }
            return adres;
        }

        // GET: Mail
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult form()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Gonder(Email m, HttpPostedFileBase myFiles, string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                MailMessage mailim = new MailMessage();
                mailim.To.Add(MailAdresi()); //alici mail adresi
                mailim.From = new MailAddress(MailAdresi());//gönderilen mail hesabı
                mailim.Subject = "A101 Sayfasından Bir Mesajınız Var: " + m.Baslik;
                mailim.Body = "Gönderen Kişinin E-Postası: " + m.UserEmail + "<br> Sayın yetkili," + m.AdSoyad + "Kişisinden gelan mesaşın içeriği aşağıdadır. <br>" + m.Icerik;
                mailim.IsBodyHtml = true;//mail html formatında olması varsayılır.
                                         //eğer bir dosya eklenmişse 
                if (myFiles != null)
                {
                    mailim.Attachments.Add(new Attachment(myFiles.InputStream, myFiles.FileName));
                }

                //SMTP istemci ayarları
                SmtpClient smtp = new SmtpClient("smtp.yandex.com", 587);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(MailAdresi(), MailSifresi());

                try
                {
                    smtp.Send(mailim);
                    TempData["Message"] = "Mesajınız başarıyla gönderilmiştir.";
                }
                catch (Exception ex)
                {//hata varsa
                    TempData["Message"] = "Mesajınız gönderilemedi. Hata nedeni:" + "Robot doğrulaması başarısız oldu!";
                }
                return RedirectToAction("Iletisim", "AnaSayfa");
            }
            else
            {
                TempData["hata"] = 1;
                return RedirectToAction("Iletisim", "AnaSayfa");
            }
        }        
        
        [HttpPost]
        public ActionResult Gonderuye(EmailUye m, HttpPostedFileBase myFiles, string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                string email = Session["email"].ToString();
                
                MailMessage mailim = new MailMessage();
                mailim.To.Add(m.UserEmailu); //alici mail adresi
                mailim.From = new MailAddress(MailAdresi());//gönderilen mail hesabı
                mailim.Subject = "A101 Sayfasından Bir Mesajınız Var: " + m.Basliku;
                mailim.Body = "<h2>Gönderen Bilgileri</h2>" +
               "<p><strong>Gönderen Kişinin E-Postası:</strong> " + email + "</p>" +
               "<p><strong>Gönderen Kişi:</strong> " + m.UserAdiu + "</p>" +
               "<hr>" +
               "<p>Sayın Kullanıcı, <strong>" + m.AdSoyadu + "</strong> tarafından gönderilen mesajın içeriği aşağıda yer almaktadır:</p>" +
               "<blockquote style='background-color:#f9f9f9;padding:15px;border-left:5px solid #ccc;'>" + m.Iceriku + "</blockquote>";

                mailim.IsBodyHtml = true;//mail html formatında olması varsayılır.
                                         //eğer bir dosya eklenmişse 
                if (myFiles != null)
                {
                    mailim.Attachments.Add(new Attachment(myFiles.InputStream, myFiles.FileName));
                }

                //SMTP istemci ayarları
                SmtpClient smtp = new SmtpClient("smtp.yandex.com", 587);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(MailAdresi(), MailSifresi());

                try
                {
                    smtp.Send(mailim);
                    TempData["Message"] = "Mesajınız başarıyla gönderilmiştir.";
                }
                catch (Exception ex)
                {//hata varsa
                    TempData["Message"] = "Mesajınız gönderilemedi. Hata nedeni:" + "Robot doğrulaması başarısız oldu!";
                }
                return RedirectToAction("IletisimPost", "UyeIslem");
            }
            else
            {
                TempData["hata"] = 1;
                return RedirectToAction("IletisimPost", "UyeIslem");
            }
        }
    }
}