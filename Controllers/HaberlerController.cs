using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace A101_WEB.Controllers
{
    public class HaberlerController : Controller
    {   
        A101WEBEntities db = new A101WEBEntities();
        Sinifim cs = new Sinifim();
        // GET: Haberler
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult HaberlerDetay(int id)
        {

            var urun = db.TBLHABER.Find(id);

            ViewBag.resimler = db.TBLHABERRESIM.Where(x => x.HABERID == id).ToList();

            //Bu blog için ortalama puan hesaplayalım:Toplam Yıldız/Yorum Sayısı
            double ortyildiz;
            int yorumsayisi = db.TBLHABERYORUM.Where(x => x.HABERID == id && x.DURUM == true && x.KUDURUM != false).Count();
            if (yorumsayisi != 0)
            {
                int topyildiz = Convert.ToInt32(db.TBLHABERYORUM.Where(z => z.HABERID == id && z.DURUM == true && z.KUDURUM != false).Sum(y => y.YILDIZ));

                ortyildiz = Convert.ToDouble(Convert.ToDouble(topyildiz) / Convert.ToDouble(yorumsayisi));

                ViewBag.ortpuan = ortyildiz;
            }
            //detaya gittiğinde görüntülenme sayısını 1 artır

            urun.GORUNTULEME++;
            db.SaveChanges();


            return View("HaberlerDetay", urun);

        }
        public PartialViewResult PartialHaberYorumlarList(int id) ///////////////////////////////////////// düzenleniyor
        { // Hem üyelerin hem de adminlerin e-posta adreslerini alıyoruz
            var uyelerVeAdminler = db.TBLUYELER
                   .Where(x => x.DURUM == true)
                   .Select(x => x.MAIL)
                   .Union(db.TBLADMIN
                   .Where(x => x.DURUM == true) // Adminler için DURUM kontrolü gerekli ise ekleyebilirsiniz
                   .Select(x => x.EMAIL)) // Burada EMAIL olarak güncelledik
                   .ToList();

            // Ardından, bu e-posta adreslerine sahip kullanıcıların yorumlarını alıyoruz
            var yorumlar = db.TBLHABERYORUM
                   .Where(x => uyelerVeAdminler.Contains(x.MAIL) && x.DURUM == true && x.KUDURUM != false).OrderByDescending(x => x.HABERID).ToList();

            // Yorumları PartialView'a gönderiyoruz
            return PartialView(yorumlar);
        }

        public PartialViewResult PartialDuyuruResimler(int id)
        {
            var hresimler = db.TBLHABERRESIM.Where(x => x.HABERID == id).ToList();

            return PartialView(hresimler);
        }


        string haberrobot;

        public PartialViewResult PartialHaberYorumYap(int id)
        {
            id=id;
            string[] dizi = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "a", "d", "D", "e", "E", "f", "F", "b", "B", "h", "H", "n", "n", "m", "M", "r", "R", "t", "T", "y", "Y" };
            Random rastgele = new Random();
            string robot = "";
            for (int i = 0; i < 7; i++)
            {
                // robot1 += dizi[rastgele.Next(0, dizi.Length)];
                int sayi = rastgele.Next(0, dizi.Length);
                robot += dizi[sayi];
            }
            haberrobot = robot;
            ViewBag.robot = haberrobot;

            ViewBag.blogid = id; //hatalı alan
            return PartialView();
        }

        [HttpPost]
        public PartialViewResult PartialHaberYorumYap(TBLHABERYORUM y, string robot1, string robot2)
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
                TBLHABERYORUM yeni = new TBLHABERYORUM();
                yeni.ADSOYAD = y.ADSOYAD;
                yeni.YORUM = y.YORUM;
                yeni.HABERID = y.HABERID; //hatalı alan
                yeni.MAIL = y.MAIL;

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
                yeni.YILDIZ = y.YILDIZ;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.TBLHABERYORUM.Add(yeni);



                db.SaveChanges();
              //  TempData["haberyorumyapildi"] = 1;
                Response.Redirect("/Haberler/HaberlerDetay/" + y.HABERID);
                return PartialView();
            }
            else
            {
                TempData["hata"] = 1;
                Response.Redirect("/Haberler/HaberlerDetay/" + y.HABERID);
                return PartialView();
            }
        }
        

        public PartialViewResult FACECE()
        {
            return PartialView();
        }


    }
}