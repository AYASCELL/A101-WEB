using A101_WEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace A101_WEB.Controllers
{
    public class LoginController : Controller
    {

        A101WEBEntities db = new A101WEBEntities();
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(TBLADMIN a)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            var varmi = db.TBLADMIN.Where(x => x.KULLANICIADI == a.KULLANICIADI && x.SIFRE == a.SIFRE && x.DURUM==true).FirstOrDefault();
            if (varmi != null)
            {
                FormsAuthentication.SetAuthCookie(varmi.KULLANICIADI, true);

                Session["username"] = varmi.KULLANICIADI;
                Session["isim"] = varmi.ADSOYAD;
                Session["email"] = varmi.EMAIL;
                return RedirectToAction("Index", "AdministratorPanel");

            }
            else
            {
                TempData["hata"] = 1;
                return View();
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