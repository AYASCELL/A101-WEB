using A101_WEB.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace A101_WEB.Controllers
{
    public class AnaSayfaController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();
        Sinifim cs = new Sinifim();
        
        // GET: AnaSayfa
        public ActionResult Index()
        {
            cs.anasayfatablom = db.TBLANASAYFA.ToList();

            cs.blogtablom = db.TBLYAZI.Where(x => x.DURUM==true).ToList();

            cs.habertablom = db.TBLHABER.Where(x => x.DURUM == true).ToList();

            cs.yorumtablom = db.TBLYORUM.Where(x => x.DURUM == true && x.KUDURUM!=false).ToList();
            cs.ziyaretyorumtablom = db.TBLZIYARETYORUM.Where(x => x.DURUM == true).ToList();

            cs.anasayfagalerim = db.TBLANASAYFAGALERI.OrderByDescending(x=>x.ID).ToList();

            return View(cs);
        }

        public ActionResult Hakkimda()
        {
            cs.anasayfatablom = db.TBLANASAYFA.ToList();

            cs.blogtablom = db.TBLYAZI.Where(x => x.DURUM == true).ToList();

            cs.yorumtablom = db.TBLYORUM.Where(x => x.DURUM == true && x.KUDURUM != false).ToList();
            cs.subeler = db.TBLSUBELER.ToList();
            cs.yonetimkurulu = db.TBLYONETIMKURULU.ToList();


            return View(cs);
        }

        string iletisimrobot;

        public ActionResult Iletisim()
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
            iletisimrobot = robot;
            ViewBag.robot = iletisimrobot;

            ViewBag.ADRES = db.TBLANASAYFA.FirstOrDefault().ADRES;
            ViewBag.TELEFON = db.TBLANASAYFA.FirstOrDefault().TELEFON;
            ViewBag.EPOSTA = db.TBLANASAYFA.FirstOrDefault().EPOSTA;
            return View();
        }

   /*   public ActionResult IletisimYap(TBLILETISIM y, string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                TBLILETISIM yeni = new TBLILETISIM();
                yeni.ADSOYAD = y.ADSOYAD;
                yeni.YORUM = y.YORUM;
                yeni.MAIL = y.MAIL;
                yeni.KONU = y.KONU;
                yeni.TELEFON = y.TELEFON;
                yeni.DURUM = true;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.TBLILETISIM.Add(yeni);
                db.SaveChanges();
                TempData["iletisimgonder"] = 1;

                return RedirectToAction("Iletisim");
            }
            else 
            {
                TempData["hata"] = 1;
                return RedirectToAction("Iletisim");
            }
        }*/

        public ActionResult TumYazilar(int urunlersayfa = 1)
        {
            var tumyazilar = db.TBLYAZI.Where(x => x.DURUM == true).OrderByDescending(x => x.YAZIID).ToList().ToPagedList(urunlersayfa, 6);

            return View(tumyazilar);
        }

        public ActionResult TumYazilarT()
        {
            var tumyazilar = db.TBLYAZI.Where(x => x.DURUM == true).OrderByDescending(x => x.YAZIID).ToList();

            return View(tumyazilar);
        }


        public PartialViewResult sagtarafyazipartial()
        {
            var populeryazilar = db.TBLYAZI.Where(x => x.DURUM == true).OrderByDescending(x => x.BEGENI).Take(3).ToList();

            return PartialView(populeryazilar);
        }

        public ActionResult TumHaberler(int haberlersayfa = 1)
        {
            var tumhaberler = db.TBLHABER.Where(x => x.DURUM == true).OrderByDescending(x => x.HABERID).ToList().ToPagedList(haberlersayfa, 6); ;

            return View(tumhaberler);
        }

        public ActionResult TumHaberlerT()
        {
            var tumhaberler = db.TBLHABER.Where(x => x.DURUM == true).OrderByDescending(x => x.HABERID).ToList();

            return View(tumhaberler);
        }

        public ActionResult Takim()
        {
            cs.personeltablom = db.TBLPERSONEL.Where(x => x.DURUM == true).ToList();
            cs.yonetimkurulu = db.TBLYONETIMKURULU.Where(x => x.DURUM == true).ToList();

            return View(cs);
        }

        public PartialViewResult sagtarafhaberpartial()
        {
            var populerhaberler = db.TBLHABER.Where(x => x.DURUM == true).OrderByDescending(x => x.HABERID).Take(3).ToList();

            return PartialView(populerhaberler);
        }

        string ziyaretrobot;

        public PartialViewResult PartialZiyaretYorumYap()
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
            ziyaretrobot = robot;
            ViewBag.robot = ziyaretrobot;
            return PartialView();
        }

        [HttpPost]
        public PartialViewResult PartialZiyaretYorumYap(TBLZIYARETYORUM yz ,string robot1, string robot2)
        {
            if (robot1 == robot2)
            {
                TBLZIYARETYORUM yeni = new TBLZIYARETYORUM();
                yeni.ADSOYAD = yz.ADSOYAD;
                yeni.YORUM = yz.YORUM;
                yeni.MAIL = yz.MAIL;
                yeni.YILDIZ = yz.YILDIZ;
                yeni.DURUM = false;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.TBLZIYARETYORUM.Add(yeni);
                db.SaveChanges();
                TempData["yaziyorumyapildi"] = 1;
                Response.Redirect("Index"/* + yz.ZIYARETYORUMID*/);
                return PartialView();
            }
            else 
            {
                TempData["hata"] = 1;
                Response.Redirect("Index"/* + yz.ZIYARETYORUMID*/);
                return PartialView();
            }
        }
        /*
        [HttpPost]
        public ActionResult Hakkimda(TBLILETISIM y)
        {
            TBLILETISIM yeni = new TBLILETISIM();
            yeni.ADSOYAD = y.ADSOYAD;
            yeni.YORUM = y.YORUM;
            yeni.MAIL = y.MAIL;
            yeni.DURUM = true;
            yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            db.TBLILETISIM.Add(yeni);
            db.SaveChanges();
            TempData["yaziyorumyapildi"] = 1;

            return RedirectToAction("Hakkimda");
        }*/


        public ActionResult FACE()
        {
            return View();
        } 
    }
}
