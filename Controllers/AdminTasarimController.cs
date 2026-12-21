using A101_WEB.Models;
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
    public class AdminTasarimController : Controller
    {
        A101WEBEntities db=new A101WEBEntities();
        Sinifim cs = new Sinifim();
        // GET: AdminTasarim
        public ActionResult AnaSayfaGaleri()
        {
            var anasayfagorselleri = db.TBLANASAYFAGALERI.ToList();
            return View(anasayfagorselleri);

        }
        //galeri düzenleme
        public ActionResult MenuResimGaleri()
        {
            cs.menugalerim = db.TBLMENURESIM.ToList();
            return View(cs);
        }

        public ActionResult AnaSayfaGorselKaydet(TBLANASAYFAGALERI yeni, HttpPostedFileBase RESIM)
        {
            TBLANASAYFAGALERI yk = new TBLANASAYFAGALERI();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adi ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/AnaSayfaResimler"), filename);//resmi klasöre at

                    //BU RESİM EĞER ENİ VEYA BOYU 1000PX DEN BÜYÜKSE RESMİ 1000PX OLACAK ŞEKİLDE KÜÇÜLTELİM
                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) //o zaman yeniden ölçeklendir 
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);//klasöre eklediğini değiştir
                    yk.ANASAYFAGORSEL = filename;
                }
                else
                {
                    return View();
                }
            }

            yk.GORSELYAZI = yeni.GORSELYAZI;
            db.TBLANASAYFAGALERI.Add(yk);
            db.SaveChanges();
            TempData["ekle"] = 1; // mesaj penceresi için
            return RedirectToAction("AnaSayfaGaleri", "AdminTasarim");
        }

        public ActionResult AnaSayfaGorselSil(int id)
        {

            var silinecekgorsel = db.TBLANASAYFAGALERI.Find(id);
            int gid = Convert.ToInt32(silinecekgorsel.ID);
            // bu resim resimler klasöründen de silinmeli

            var dosyayolu = Request.MapPath("~/AnaSayfaResimler/" + silinecekgorsel.ANASAYFAGORSEL);
            if (System.IO.File.Exists(dosyayolu))
            {
                System.IO.File.Delete(dosyayolu);
            }

            db.TBLANASAYFAGALERI.Remove(silinecekgorsel);
            db.SaveChanges();
            TempData["sil"] = 1;
            return RedirectToAction("AnaSayfaGaleri", "AdminTasarim");
        }


        [HttpPost]
        public ActionResult MenuResimGaleriGuncelle(TBLMENURESIM b, HttpPostedFileBase RESIM)
        {
            var guncellenecekyazi = db.TBLMENURESIM.Find(b.ID);
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/MenuResimler" + guncellenecekyazi.RESIM);
                if (System.IO.File.Exists(dosyayolu))
                {
                    System.IO.File.Delete(dosyayolu);
                }
                //silme islemi bitti



                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/png" || RESIM.ContentType == "image/gif")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adı ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName); //resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/MenuResimler"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(RESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    guncellenecekyazi.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }

            guncellenecekyazi.BASLIK = b.BASLIK;
            db.SaveChanges();
            TempData["guncelle"] = 1;
            return RedirectToAction("MenuResimGaleri");
        }
        /////////////////////////////////////////////////////////////////////////////////////////



        public ActionResult MenuGorselGuncelle(int id, string BASLIK, HttpPostedFileBase RESIM)
        {
            using (A101WEBEntities db = new A101WEBEntities())
            {
                var mevcutKayit = db.TBLMENURESIM.FirstOrDefault(x => x.ID == id);
                if (mevcutKayit == null)
                {
                    TempData["hata"] = "Kayıt bulunamadı!";
                    return RedirectToAction("MenuGorselGuncelleSayfasi", "AdminTasarim");
                }

                if (!string.IsNullOrEmpty(BASLIK))
                {
                    mevcutKayit.BASLIK = BASLIK;
                }

                if (RESIM != null && RESIM.ContentLength > 0)
                {
                    if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" ||
                        RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                    {
                        var fi = new FileInfo(RESIM.FileName);
                        var filename = Guid.NewGuid().ToString() + fi.Extension;
                        var path = Path.Combine(Server.MapPath("~/MenuResimler"), filename);

                        WebImage rr = new WebImage(RESIM.InputStream);
                        if (rr.Width > 1000 || rr.Height > 1000)
                        {
                            rr.Resize(1000, 1000, preserveAspectRatio: true, preventEnlarge: true);
                        }
                        rr.Save(path);

                        // Eski resmi sil (varsa)
                        if (!string.IsNullOrEmpty(mevcutKayit.RESIM))
                        {
                            var eskiResimYolu = Path.Combine(Server.MapPath("~/MenuResimler"), mevcutKayit.RESIM);
                            if (System.IO.File.Exists(eskiResimYolu))
                            {
                                System.IO.File.Delete(eskiResimYolu);
                            }
                        }

                        mevcutKayit.RESIM = filename;
                    }
                    else
                    {
                        TempData["hata"] = "Geçersiz dosya türü! Sadece JPEG, JPG, GIF veya PNG kabul edilir.";
                        return RedirectToAction("MenuGorselGuncelleSayfasi", "AdminTasarim");
                    }
                }

                db.SaveChanges();
                TempData["guncelle"] = 1; // Güncelleme başarılı mesajı
                return RedirectToAction("MenuGorselGuncelleSayfasi", "AdminTasarim");
            }
        }

        public ActionResult MenuGorselGuncelleSayfasi()
        {
            using (A101WEBEntities db = new A101WEBEntities())
            {
                var gorseller = db.TBLMENURESIM.ToList();
                return View(gorseller);
            }
        }


    }
}