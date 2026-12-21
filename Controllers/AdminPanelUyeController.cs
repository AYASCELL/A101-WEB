using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace A101_WEB.Controllers
{
    [Authorize]
    public class AdminPanelUyeController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();
        // GET: AdminPanelUye
        public ActionResult UyeListesi()
        {
            var uyeler = db.TBLUYELER.OrderByDescending(x => x.UYEID).ToList();
            return View(uyeler);
        } // bu sayfada yarın uyelerin banned cart curtunu yönetici sağlayacaktır yapılacak


        [HttpPost]
        public ActionResult UyeSil(int idd)
        {
            // Üye tablosundan ilgili kullanıcıyı bul
            var uye = db.TBLUYELER.FirstOrDefault(x => x.UYEID == idd);

            if (uye != null)
            {
                var uyeMail = uye.MAIL;

                if (!string.IsNullOrEmpty(uyeMail))
                {
                    var yorumlarToDelete = db.TBLHABERYORUM
                                            .Where(x => x.MAIL == uyeMail)
                                            .ToList();

                    if (yorumlarToDelete.Any())
                    {
                        db.TBLHABERYORUM.RemoveRange(yorumlarToDelete);
                    }
                }

                db.TBLUYELER.Remove(uye);

                db.SaveChanges();
            }
            else
            {
                // Burada üye bulunamadığında yapılacak işlem yazılacak.
            }
           // var silinecekuye = db.TBLUYELER.Find(idd);
           // db.TBLUYELER.Remove(silinecekuye);
            TempData["sil"] = 1;
            return RedirectToAction("UyeListesi");
        }

        public ActionResult UyeBan(int id)
        {
            var yorum = db.TBLUYELER.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            db.SaveChanges();
            TempData["yasak"] = 1;
            return RedirectToAction("UyeListesi");
        }


        public ActionResult UyenaBans(int id)
        {
            var yorum = db.TBLUYELER.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            db.SaveChanges();
            TempData["yasak"] = 1;
            return RedirectToAction("Yorumlar", "AdministratorPanel");
        }


        public ActionResult UyeYorumBan(int id)
        {
            var yorum = db.TBLUYELER.Find(id);
            if (yorum.DURUM == true)
            {
                yorum.DURUM = false;
            }
            else
            {
                yorum.DURUM = true;
            }
            db.SaveChanges();
            TempData["yasak"] = 1;
            return RedirectToAction("HaberYorumlar", "AdministratorPanel");
        }




    }
}