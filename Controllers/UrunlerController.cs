using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace A101_WEB.Controllers
{
    public class UrunlerController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();
        Sinifim cs = new Sinifim();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UrunlerDetay(int id)
        {
            var urun = db.TBLYAZI.Find(id);

            ViewBag.resimler = db.TBLYAZIRESIM.Where(x => x.YAZIID == id).ToList();

            //Bu blog için ortalama puan hesaplayalım:Toplam Yıldız/Yorum Sayısı
            double ortyildiz;
            int yorumsayisi = db.TBLYORUM.Where(x => x.YAZIID == id && x.DURUM == true && x.KUDURUM != false).Count();
            if (yorumsayisi != 0)
            {
                int topyildiz = Convert.ToInt32(db.TBLYORUM.Where(z => z.YAZIID == id && z.DURUM == true && z.KUDURUM != false).Sum(y => y.YILDIZ));

                ortyildiz = Convert.ToDouble(Convert.ToDouble(topyildiz) / Convert.ToDouble(yorumsayisi));

                ViewBag.ortpuan = ortyildiz;
            }
            //detaya gittiğinde görüntülenme sayısını 1 artır

            urun.GORUNTULEME++;
            db.SaveChanges();


            return View("UrunlerDetay", urun);

        }
        public PartialViewResult PartialYorumlarList(int id)
        {  // Hem üyelerin hem de adminlerin e-posta adreslerini alıyoruz
            var uyelerVeAdminler = db.TBLUYELER
                   .Where(x => x.DURUM == true)
                   .Select(x => x.MAIL)
                   .Union(db.TBLADMIN
                   .Where(x => x.DURUM == true) // Adminler için DURUM kontrolü gerekli ise ekleyebilirsiniz
                   .Select(x => x.EMAIL)) // Burada EMAIL olarak güncelledik
                   .ToList();

            // Ardından, bu e-posta adreslerine sahip kullanıcıların yorumlarını alıyoruz
            var yorumlar = db.TBLYORUM
                   .Where(x => uyelerVeAdminler.Contains(x.MAIL) && x.DURUM == true && x.KUDURUM != false).OrderByDescending(x=>x.YORUMID).ToList();

            // Yorumları PartialView'a gönderiyoruz
            return PartialView(yorumlar);
            

        }

        public PartialViewResult PartialYaziResimler(int id)
        {
            var resimler = db.TBLYAZIRESIM.Where(x => x.YAZIID == id).ToList();

            return PartialView(resimler);
        }

        string urunrobot;

        public PartialViewResult PartialYaziYorumYap(int id)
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
            urunrobot = robot;
            ViewBag.robot = urunrobot;

            ViewBag.yaziid = id;
            return PartialView();
        }

        [HttpPost]
        public PartialViewResult PartialYaziYorumYap(TBLYORUM y, string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                if (Session["email"] != null)
                {
                    // Session'da "email" değeri mevcut
                    var eemail = Session["email"];
                    var iisim = Session["isim"];
                    // email ile ilgili işlemler
                    y.MAIL = eemail.ToString();
                    y.ADSOYAD = iisim.ToString();
                }
                TBLYORUM yeni = new TBLYORUM();
                yeni.ADSOYAD = y.ADSOYAD;
                yeni.YORUM = y.YORUM;
                yeni.YAZIID = y.YAZIID;
                yeni.MAIL = y.MAIL;
                yeni.YILDIZ = y.YILDIZ;

                var admin = db.TBLADMIN.FirstOrDefault(e => e.EMAIL == y.MAIL);

                if (admin != null && Session["email"]?.ToString() == admin.EMAIL)
                {
                    yeni.DURUM = true;
                }
                else
                {
                    yeni.DURUM = false;
                }

                yeni.KUDURUM = true;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.TBLYORUM.Add(yeni);
                db.SaveChanges();
                TempData["yaziyorumyapildi"] = 1;
                Response.Redirect("/Urunler/UrunlerDetay/" + y.YAZIID);
                return PartialView();
            }
            else
            {
                TempData["hata"] = 1;
                Response.Redirect("/Urunler/UrunlerDetay/" + y.YAZIID);
                return PartialView();
            }

        }

    }
}