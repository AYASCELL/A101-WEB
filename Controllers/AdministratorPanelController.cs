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
    [Authorize]
    public class AdministratorPanelController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();

        // GET: AdministratorPanel

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AdminEkle()
        {
            var adminler = db.TBLADMIN.ToList();
            ViewBag.adm = adminler;
            return View();
        }

        [HttpPost]
        public ActionResult AdminEkle(TBLADMIN a)
        {
            TBLADMIN ya = new TBLADMIN();
            ya.ADSOYAD = a.ADSOYAD;
            ya.KULLANICIADI = a.KULLANICIADI;
            ya.EMAIL = a.EMAIL;
            ya.SIFRE = a.SIFRE;
            ya.DURUM = false;
            db.TBLADMIN.Add(ya);
            db.SaveChanges();
            TempData["admin"] = 1;
            return RedirectToAction("Index", "AdministratorPanel");
        }

        public ActionResult Yorumlar(int yorumsayfa=1)
        {
            var yorumlar = db.TBLYORUM.OrderByDescending(x => x.YORUMID).ToList().ToPagedList(yorumsayfa, 10);
            return View(yorumlar);
        }

        public ActionResult YorumSil(int id)
        {
            var silinecekyorum = db.TBLYORUM.Find(id);
            db.TBLYORUM.Remove(silinecekyorum);
            TempData["yorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("Yorumlar");
        }

        public ActionResult AdminGosterGizle(int id)
        {
            var yorum = db.TBLADMIN.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            TempData["g"] = 1;
            db.SaveChanges();
            return RedirectToAction("AdminEkle", "AdministratorPanel");
        }

        public ActionResult GosterGizle(int id)
        {
            var yorum = db.TBLYORUM.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            TempData["gg"] = 1;
            db.SaveChanges();
            return RedirectToAction("Yorumlar");
        }

        public ActionResult ZiyaretYorumlar()
        {
            var yorumlar = db.TBLZIYARETYORUM.OrderByDescending(x => x.ZIYARETYORUMID).ToList();
            return View(yorumlar);
        }

        public ActionResult ZiyaretYorumSil(int id)
        {
            var silinecekyorum = db.TBLZIYARETYORUM.Find(id);
            db.TBLZIYARETYORUM.Remove(silinecekyorum);
            TempData["ziyaretyorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("ZiyaretYorumlar");
        }

        public ActionResult ZiyaretGosterGizle(int id)
        {
            var yorum = db.TBLZIYARETYORUM.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            TempData["ggg"] = 1;
            db.SaveChanges();

            return RedirectToAction("ZiyaretYorumlar");
        }

    /*    public ActionResult IletisimYorumlar()
        {
            var yorumlar = db.TBLZIYARETYORUM.OrderByDescending(x => x.ZIYARETYORUMID).ToList();
            return View(yorumlar);
        }

        public ActionResult IletisimYorumSil(int id)
        {
            var silinecekyorum = db.TBLZIYARETYORUM.Find(id);
            db.TBLZIYARETYORUM.Remove(silinecekyorum);
            TempData["ziyaretyorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("ZiyaretYorumlar");
        }*/

        public ActionResult HaberGosterGizle(int id)
        {
            var yorum = db.TBLHABERYORUM.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            db.SaveChanges();
            TempData["haberg"] = 1;
            return RedirectToAction("HaberYorumlar");
        }

        ////////////////////////////////////////////////

        public ActionResult HaberYorumlar(int hyorumsayfa = 1)
        {
            var yorumlar = db.TBLHABERYORUM.OrderByDescending(x => x.HABERYORUMID).ToList().ToPagedList(hyorumsayfa, 10);
            return View(yorumlar);
        }

        public ActionResult HaberYorumSil(int id)
        {
            var silinecekyorum = db.TBLHABERYORUM.Find(id);
            db.TBLHABERYORUM.Remove(silinecekyorum);
            TempData["haberyorumsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("HaberYorumlar");
        }

        /*   public ActionResult HaberGosterGizle(int id)
           {
               var yorummm = db.TBLHABERYORUM.Find(id);

               if (yorummm.DURUM == true)
               {
                   yorummm.DURUM = false;
               }
               else
               {
                   yorummm.DURUM = true;
               }
               db.SaveChanges();
               return RedirectToAction("HaberYorumlar");
           }*/

        public ActionResult AdminSil(int id)
        {
            var silinecekadmin = db.TBLADMIN.Find(id);
            db.TBLADMIN.Remove(silinecekadmin);
            TempData["adminsil"] = 1;
            db.SaveChanges();
            return RedirectToAction("AdminEkle");
        }

        public ActionResult SifreGuncelle()
        {
            string email = Session["email"].ToString();

            var adminbul = db.TBLADMIN.Where(x => x.EMAIL.Equals(email)).FirstOrDefault();

            string sifre = adminbul.SIFRE;
            ViewBag.sf = sifre;

            return View();
        }

        [HttpPost]
        public ActionResult SifreGuncelle(string es, string ys1, string ys2)
        {
            string email = Session["email"].ToString();

            var adminbul = db.TBLADMIN.Where(x => x.EMAIL.Equals(email)).FirstOrDefault();

            string sifre = adminbul.SIFRE;

            // if (es != "" && ys1 != "" && ys2 != "")
            //  { 
            if (es == sifre && ys1 == ys2 && es != ys1 && es != ys2)
            {
                adminbul.SIFRE = ys1;
                db.SaveChanges();
                TempData["sifreguncelle"] = 1;
                return RedirectToAction("Index");

            }
            // TempData["hata"] = 1;
            //      return View();
            //  }
            TempData["hata"] = 1;
            return View();
        }

    }
}