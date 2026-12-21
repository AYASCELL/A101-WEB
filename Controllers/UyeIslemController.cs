using A101_WEB.Models;
using Microsoft.Ajax.Utilities;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace A101_WEB.Controllers
{
    public class UyeIslemController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();
        Sinifim cs = new Sinifim();
        // GET: UyeIslem
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Mesajlar(int mesajlarsayfa = 1)
        {
            string email = Session["email"].ToString();
           // string kullaniciasdfghjadi = Session["kullaniciadi"].ToString();   
            cs.yorumtablom = db.TBLYORUM.Where(x => x.MAIL == email).OrderByDescending(x => x.YORUMID).ToList();
            cs.haberyorumtablom = db.TBLHABERYORUM.Where(x => x.MAIL == email).OrderByDescending(x => x.HABERYORUMID).ToList(); 
            return View(cs);
        }
        string sifree;
        string kullanicuadi;
        string emaill;
        string sehirr;
        string adsoyadd;
        int uyeidd;
        public ActionResult Bilgi()
        {

            string email = Session["email"].ToString();
            var adminbul = db.TBLUYELER.Where(x => x.MAIL.Equals(email)).FirstOrDefault();
            
            //  string sifre = adminbul.SIFRE;
            sifree = adminbul.SIFRE.ToString();
            kullanicuadi = adminbul.KULLANICIADI.ToString();
            emaill = adminbul.MAIL.ToString();
            adsoyadd = adminbul.ADSOYAD.ToString();
            sehirr = adminbul.SEHIR.ToString();


            ViewBag.sf = sifree;
            ViewBag.vbkullaniciadi = kullanicuadi;
            ViewBag.vbemail = emaill;
            ViewBag.vbadsoyad = adsoyadd;
            ViewBag.vbsehir = sehirr;

            return View();
        }

        public ActionResult HesapBilgi()
        {
            string email = Session["email"].ToString();
            var adminbul = db.TBLUYELER.Where(x => x.MAIL.Equals(email)).FirstOrDefault();
            kullanicuadi = adminbul.KULLANICIADI.ToString();
            emaill = adminbul.MAIL.ToString();
            adsoyadd = adminbul.ADSOYAD.ToString();
            sehirr = adminbul.SEHIR.ToString();
            uyeidd = adminbul.UYEID;

            ViewBag.bvbkullaniciadi = kullanicuadi;
            ViewBag.bvbuyeid = uyeidd.ToString();
            ViewBag.bvbemail = emaill;
            ViewBag.bvbadsoyad = adsoyadd;
            ViewBag.bvbsehir = sehirr;


            return View();
        }

        string iletisimrobott;
        public ActionResult IletisimPost()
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
            iletisimrobott = robot;
            ViewBag.robotu = iletisimrobott;
            string email = Session["email"].ToString();
            var adminbul = db.TBLUYELER.Where(x => x.MAIL.Equals(email)).FirstOrDefault();
            kullanicuadi = adminbul.KULLANICIADI.ToString();
            ViewBag.UserAdi = kullanicuadi;
            return View();
        }

        [HttpPost]
        public ActionResult SifreGuncelle(string es, string ys1, string ys2)
        {
            string email = Session["email"].ToString();
              //  string emaill = Session["email"].ToString();

            var adminbul = db.TBLUYELER.Where(x => x.MAIL.Equals(email)).FirstOrDefault();

            string sifre = adminbul.SIFRE.ToString(); 
           //sifree = adminbul.SIFRE.ToString(); 
           //kullanicuadi = adminbul.KULLANICIADI.ToString();
           //emaill = adminbul.MAIL.ToString();

            if (es == sifre && ys1 == ys2 && es != ys1 && es != ys2)
            {
                adminbul.SIFRE = ys1;
                db.SaveChanges();
                TempData["sifreguncelle"] = 1;
                //return RedirectToAction("Bilgi");
                return RedirectToAction("Bilgi", "UyeIslem");   
            }
            TempData["hata"] = 1;
            return RedirectToAction("Bilgi", "UyeIslem");
        }

        [HttpPost]
        public ActionResult BilgiGuncelle(string ADSOYAD, string KULLANICIADI, string MAIL, string SEHIR)
        {
            string email = Session["email"].ToString();
            //  string emaill = Session["email"].ToString();

            var adminbul = db.TBLUYELER.Where(x => x.MAIL.Equals(email)).FirstOrDefault();

         //   string sifre = adminbul.SIFRE.ToString();
            //sifree = adminbul.SIFRE.ToString(); 
            //kullanicuadi = adminbul.KULLANICIADI.ToString();
            //emaill = adminbul.MAIL.ToString();

           // if (es == sifre && ys1 == ys2 && es != ys1 && es != ys2)
        //    {
                adminbul.ADSOYAD = ADSOYAD;
                adminbul.KULLANICIADI = KULLANICIADI;
               // adminbul.MAIL = MAIL;
                adminbul.SEHIR = SEHIR;
                db.SaveChanges();
                TempData["guncelle"] = 1;
                return RedirectToAction("Bilgi");

          //  }
          //  TempData["hata"] = 1;
         //   return View();
        }

        public ActionResult UyeUrunYorumSil(int id)
        {
            var silinecekyorum = db.TBLYORUM.Find(id);
            db.TBLYORUM.Remove(silinecekyorum);
            TempData["yorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("Mesajlar");
        }

        public ActionResult UyeDuyuruYorumSil(int id)
        {
            var hsilinecekyorum = db.TBLHABERYORUM.Find(id);
            db.TBLHABERYORUM.Remove(hsilinecekyorum);
            TempData["yorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("Mesajlar");
        }

        public ActionResult KuGosterGizle(int id)
        {
            var yorum = db.TBLYORUM.Find(id);
            if (yorum.KUDURUM == true)
            {
                yorum.KUDURUM = false;
            }
            else
            {
                yorum.KUDURUM = true;
            }
            db.SaveChanges();
            TempData["duzen"] = 1;
            return RedirectToAction("Mesajlar");
        }

        public ActionResult KuDuyuruGosterGizle(int id)
        {
            var duyorum = db.TBLHABERYORUM.Find(id);
            if (duyorum.KUDURUM == true)
            {
                duyorum.KUDURUM = false;
            }
            else
            {
                duyorum.KUDURUM = true;
            }
            db.SaveChanges();
            TempData["duzen"] = 1;
            return RedirectToAction("Mesajlar");
        }

        public ActionResult HesapiSil(int idd)
        {
            var silinecekuye = db.TBLUYELER.Find(idd);
            db.TBLUYELER.Remove(silinecekuye);
            db.SaveChanges();
            TempData["hesapsil"] = 1;
            return RedirectToAction("Index", "AnaSayfa");
        }

        public ActionResult UyeninBan(int id)
        {
            var yorum = db.TBLUYELER.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            db.SaveChanges();
            FormsAuthentication.SignOut();
            Session.Clear();
            TempData["hesapsil"] = 1;
            return RedirectToAction("Index", "AnaSayfa");
        }
    }
}