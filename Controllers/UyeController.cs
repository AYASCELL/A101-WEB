using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace A101_WEB.Controllers
{
    public class UyeController : Controller
    {
        // GET: Uye

        A101WEBEntities db = new A101WEBEntities();
        public ActionResult Index()
        {
            return View();
        }

        string uyerobot;

        public ActionResult UyelikIslem() // burayı ayarla len
        {
            string[] dizi = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "a", "d", "D", "e", "E", "f", "F", "b", "B", "h", "H", "n", "n", "m", "M", "r", "R", "t", "T", "y", "Y" };
            Random rastgele = new Random();
            string robot = "";
            for (int i = 0; i < 7; i++)
            {
                // robot1 += dizi[rastgele.Next(0, dizi.Length)];
                int sayi = rastgele.Next(0, dizi.Length);
                robot += dizi[sayi];
            }
            uyerobot = robot;
            ViewBag.robot = uyerobot;
            return View();
        }

        [HttpPost]
        public ActionResult UyeOl(TBLUYELER yu, string s1, string s2, string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                if (s1 == s2)
                {
                    TBLUYELER yeni = new TBLUYELER();
                    yeni.ADSOYAD = yu.ADSOYAD;
                    yeni.SEHIR = yu.SEHIR;
                    yeni.KULLANICIADI = yu.KULLANICIADI;
                    yeni.MAIL = yu.MAIL;
                    yeni.SIFRE = s1;
                    yeni.CINSIYET = yu.CINSIYET;
                    yeni.DURUM = true;
                    db.TBLUYELER.Add(yeni);
                    db.SaveChanges();
                    TempData["yu"] = 1;

                    return RedirectToAction("Index", "AnaSayfa");

                }
                else
                {
                    TempData["hata"] = 1;
                    return RedirectToAction("UyelikIslem", "Uye");
                }
            }
            else
            {
                TempData["robothata"] = 1;

                return RedirectToAction("UyelikIslem", "Uye");
            }
        }

        /*   public ActionResult UyeGiris()
           {
               return View();
           }*/

        [HttpPost]
        public ActionResult UyeGiris(TBLUYELER a)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            var varmi = db.TBLUYELER.Where(x => x.KULLANICIADI == a.KULLANICIADI && x.SIFRE == a.SIFRE).FirstOrDefault();
            if (varmi != null)
            {
                var yasaklimi = db.TBLUYELER.Where(x => x.KULLANICIADI == varmi.KULLANICIADI && x.SIFRE == varmi.SIFRE).FirstOrDefault().DURUM;
                if (yasaklimi!=false)
                {
                    FormsAuthentication.SetAuthCookie(varmi.MAIL, false);

                    Session["username"] = varmi.KULLANICIADI;
                    Session["isim"] = varmi.ADSOYAD;
                    Session["email"] = varmi.MAIL;
                    Session["UYEID"] = varmi.UYEID;
                    Session["SIFRE"] = varmi.SIFRE;
                    Session["ADRES"] = varmi.SEHIR;
                    TempData["oturumac"] = 1;
                    return RedirectToAction("Index", "AnaSayfa");
                }
                else
                {
                    TempData["banyedin"] = 1;
                    return RedirectToAction("UyelikIslem", "Uye");
                }
            }
            else//KULLANICI YANLIŞ BİLGİ GİRDUYSE
            {
                TempData["hata"] = 1;
                return RedirectToAction("UyelikIslem", "Uye");
            }


        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            TempData["cikisyap"] = 1;
            return RedirectToAction("Index", "AnaSayfa");
        }
    }
}