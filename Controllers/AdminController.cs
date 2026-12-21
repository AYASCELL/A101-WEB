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
    public class AdminController : Controller
    {
        A101WEBEntities db = new A101WEBEntities();
        Sinifim cs = new Sinifim();
        // GET: Admin
        public ActionResult Index()
        {
            // var yazilar = db.TBLYAZI.OrderByDescending(x => x.YAZIID).ToList();
            //  return View(yazilar);
            return View();
        }

        public ActionResult YaziYonetim(int ysayfa = 1)////BİTTTİ
        {
            var yazilar = db.TBLYAZI.Where(x => x.DURUM == true).OrderByDescending(x => x.YAZIID).ToList().ToPagedList(ysayfa, 10);
            return View(yazilar);
        }

        public ActionResult YeniYazi()////BİTTTİ
        {
            return View();
        }

        public ActionResult YeniYonetim()////BİTTTİ
        {
            return View();
        }

        public ActionResult YeniHaber()
        {
            return View();
        }


        ///////////////////////////////////////////////////////////

        public ActionResult HaberYonetim(int hsayfa = 1)
        {
            var haberler = db.TBLHABER.Where(x=>x.DURUM==true).OrderByDescending(x => x.HABERID).ToList().ToPagedList(hsayfa, 10);
            return View(haberler);
        }

   
        public ActionResult TakimYonetim()
        {
            cs.personeltablom = db.TBLPERSONEL.Where(x => x.DURUM == true).OrderByDescending(x => x.PERID).ToList();
            cs.yonetimkurulu = db.TBLYONETIMKURULU.Where(x => x.DURUM == true).OrderByDescending(x => x.ID).ToList();


            return View(cs);
        }

        public ActionResult YeniPersonel()
        {
            return View();
        }
        public ActionResult YaziGetir(int id)
        {
            var yazi = db.TBLYAZI.Find(id);
            return View("YaziGetir", yazi);
        }


        [HttpPost]
        [ValidateInput(false)]//Summernote için

        /////////////////////////////////////////////////////////////////////////////// YAZI GUNCELLE
        public ActionResult YeniYazi(TBLYAZI yeni, HttpPostedFileBase RESIM)////BİTTTİ
        {
            TBLYAZI yk = new TBLYAZI();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/png" || RESIM.ContentType == "image/gif")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adı ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName); //resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/Resimler"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(RESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    yk.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }
            yk.BASLIK = yeni.BASLIK;
            yk.TARIH = yeni.TARIH;
            yk.OZET = yeni.OZET;
            yk.BEGENI = 0;
            yk.KATEGORI = "Türkiye";
            yk.DURUM = true;
            yk.YAZAR = yeni.YAZAR;
            yk.ACIKLAMA = yeni.ACIKLAMA;
            yk.GORUNTULEME = 0;
            if (yeni.FIYAT!=null)
            {
              yk.FIYAT = yeni.FIYAT;
            }
            db.TBLYAZI.Add(yk);
            db.SaveChanges();

            TempData["ekle"] = 1; //mesaj penceresi için


            return RedirectToAction("YaziYonetim");
        }


        [HttpPost]
        [ValidateInput(false)]//Summernote için
        public ActionResult YeniYonetim(TBLYONETIMKURULU yeni, HttpPostedFileBase RESIM)////BİTTTİ   //YENİ YONETIM KURULU
        {
            TBLYONETIMKURULU yyk = new TBLYONETIMKURULU();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/png" || RESIM.ContentType == "image/gif")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adı ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName); //resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/YonetimKuruluResim"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(RESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    yyk.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }
            yyk.ADSOYAD = yeni.ADSOYAD;
            yyk.MAIL = yeni.MAIL;
            yyk.UNVAN = yeni.UNVAN;
            yyk.DURUM = true;
            yyk.OZGECMIS = yyk.OZGECMIS;
            db.TBLYONETIMKURULU.Add(yyk);
            db.SaveChanges();

            TempData["ekle"] = 1; //mesaj penceresi için


            return RedirectToAction("TakimYonetim");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult YeniPersonel(TBLPERSONEL yeni, HttpPostedFileBase RESIM)   //YENİ PERSONEL
        {
            TBLPERSONEL pyk = new TBLPERSONEL();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/png" || RESIM.ContentType == "image/gif")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adı ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName); //resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/PersonelResim"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(RESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    pyk.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }
            pyk.ADSOYAD = yeni.ADSOYAD;
            pyk.MAIL = yeni.MAIL;
            pyk.GOREVI = yeni.GOREVI;
            pyk.DURUM = true;
            pyk.OZGECMIS = yeni.OZGECMIS;

            db.TBLPERSONEL.Add(pyk);
            db.SaveChanges();

            TempData["ekle"] = 1; //mesaj penceresi için


            return RedirectToAction("TakimYonetim");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult YeniHaber(TBLHABER yeni, HttpPostedFileBase HABERRESIM) //////////////  HABER
        {
            TBLHABER hyk = new TBLHABER();
            if (HABERRESIM != null & HABERRESIM.ContentLength > 0)
            {
                if (HABERRESIM.ContentType == "image/jpeg" || HABERRESIM.ContentType == "image/jpg" || HABERRESIM.ContentType == "image/png" || HABERRESIM.ContentType == "image/gif")
                {
                    var fi = new FileInfo(HABERRESIM.FileName);//resim adı ve uzantısı
                    var filename = Path.GetFileName(HABERRESIM.FileName); //resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/HaberResimler"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(HABERRESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    hyk.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }
            hyk.BASLIK = yeni.BASLIK;
            hyk.TARIH = yeni.TARIH;
            hyk.OZET = yeni.OZET;
            hyk.BEGENI = 0;
            hyk.DURUM = true;
            hyk.YAZAR = yeni.YAZAR;
            hyk.ACIKLAMA = yeni.ACIKLAMA;
            hyk.GORUNTULEME = 0;
            db.TBLHABER.Add(hyk);
            db.SaveChanges();

            TempData["haberekle"] = 1; //mesaj penceresi için


            return RedirectToAction("HaberYonetim");
        }


        [ValidateInput(false)]//summernote için 
        public ActionResult YaziGuncelle(TBLYAZI b, HttpPostedFileBase RESIM) ////BİTTTİ ////////////////////////////////////////////////////////////////////////////////////
        {
            var guncellenecekyazi = db.TBLYAZI.Find(b.YAZIID);
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/Resimler" + guncellenecekyazi.RESIM);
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
                    var path = Path.Combine(Server.MapPath("~/Resimler"), filename); //resmi klasöre at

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
            guncellenecekyazi.YAZAR = b.YAZAR;
            guncellenecekyazi.TARIH = b.TARIH;
            guncellenecekyazi.OZET = b.OZET;
            guncellenecekyazi.ACIKLAMA = b.ACIKLAMA;

            if (b.FIYAT != null)
            {
                guncellenecekyazi.FIYAT = b.FIYAT;
            }
            db.SaveChanges();
            TempData["guncelle"] = 1;
            return RedirectToAction("YaziYonetim");
        }

        

        

        


      

        public ActionResult HaberGetir(int id)
        {
            var yazi = db.TBLHABER.Find(id);
            return View("HaberGetir", yazi);
        }

        public ActionResult YonetimGetir(int id)
        {
            var yazi = db.TBLYONETIMKURULU.Find(id);
            return View("YonetimGetir", yazi);
        }

        public ActionResult PersonelGetir(int id)
        {
            var yazi = db.TBLPERSONEL.Find(id);
            return View("PersonelGetir", yazi);
        }

        [ValidateInput(false)]
        public ActionResult YonetimGuncelle(TBLYONETIMKURULU b, HttpPostedFileBase RESIM)
        {
            var guncellenecekyazi = db.TBLYONETIMKURULU.Find(b.ID);
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/YonetimKuruluResim" + guncellenecekyazi.RESIM);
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
                    var path = Path.Combine(Server.MapPath("~/YonetimKuruluResim"), filename); //resmi klasöre at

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
            guncellenecekyazi.ADSOYAD = b.ADSOYAD;
            guncellenecekyazi.MAIL = b.MAIL;
            guncellenecekyazi.UNVAN = b.UNVAN;
            guncellenecekyazi.DURUM = true;
            guncellenecekyazi.OZGECMIS= b.OZGECMIS;
            db.SaveChanges();
            TempData["guncelle"] = 1;
            return RedirectToAction("TakimYonetim");
        }

        [ValidateInput(false)]
        public ActionResult PersonelGuncelle(TBLPERSONEL b, HttpPostedFileBase RESIM)
        {
            var guncellenecekyazi = db.TBLPERSONEL.Find(b.PERID);
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/PersonelResim" + guncellenecekyazi.RESIM);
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
                    var path = Path.Combine(Server.MapPath("~/Resimler"), filename); //resmi klasöre at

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
            guncellenecekyazi.ADSOYAD = b.ADSOYAD;
            guncellenecekyazi.MAIL = b.MAIL;
            guncellenecekyazi.GOREVI = b.GOREVI;
            guncellenecekyazi.DURUM = true;
            guncellenecekyazi.OZGECMIS = b.OZGECMIS;
            db.SaveChanges();
            TempData["guncelle"] = 1;
            return RedirectToAction("TakimYonetim");
        }

        [ValidateInput(false)]//summernote için 
        public ActionResult HabGuncelle(TBLHABER b, HttpPostedFileBase RESIM) ////BİTTTİ ////////////////////////////////////////////////////////////////////////////////////
        {
            var guncellenecekyazi = db.TBLHABER.Find(b.HABERID);
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/HaberResimler" + guncellenecekyazi.RESIM);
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
                    var path = Path.Combine(Server.MapPath("~/HaberResimler"), filename); //resmi klasöre at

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
            guncellenecekyazi.YAZAR = b.YAZAR;
            guncellenecekyazi.TARIH = b.TARIH;
            guncellenecekyazi.OZET = b.OZET;
            guncellenecekyazi.ACIKLAMA = b.ACIKLAMA;
            db.SaveChanges();
            TempData["haberguncelle"] = 1;
            return RedirectToAction("HaberYonetim");
        }


        public ActionResult YonetimSil(int id)
        {
            var silinecekyazi = db.TBLYONETIMKURULU.Find(id);
            silinecekyazi.DURUM = false;
            db.SaveChanges();
            TempData["sil"] = 1;
            return RedirectToAction("TakimYonetim");
        }

        public ActionResult PersonelSil(int idd)
        {
            var silinecekyazi = db.TBLPERSONEL.Find(idd);
            silinecekyazi.DURUM = false;
            db.SaveChanges();
            TempData["sil"] = 1;
            return RedirectToAction("TakimYonetim");
        }


        public ActionResult HaberSil(int id)
        {
            // YAZI tablosundan ilgili YAZI bul
            var yazi = db.TBLHABER.FirstOrDefault(x => x.HABERID == id);

            if (yazi != null)
            {
                int yazidi = yazi.HABERID;

                // YAZI kaydının kendi resim dosyasını sil
                if (!string.IsNullOrEmpty(yazi.RESIM))
                {
                    var anaResimYolu = Request.MapPath("~/HaberResimler/" + yazi.RESIM);
                    if (System.IO.File.Exists(anaResimYolu))
                    {
                        System.IO.File.Delete(anaResimYolu);
                    }
                }

                // YAZIID'ye göre yorumları bul
                var yaziyorumToDelete = db.TBLHABERYORUM
                                            .Where(x => x.HABERID == yazidi)
                                            .ToList();
                // YAZIID'ye göre resimleri bul
                var yaziresimToDelete = db.TBLHABERRESIM
                                            .Where(x => x.HABERID == yazidi)
                                            .ToList();

                // Yorumları sil
                if (yaziyorumToDelete.Any())
                {
                    db.TBLHABERYORUM.RemoveRange(yaziyorumToDelete);
                }

                // Resimleri sil
                if (yaziresimToDelete.Any())
                {
                    foreach (var resim in yaziresimToDelete)
                    {
                        var dosyayolu = Request.MapPath("~/HaberResimler/" + resim.RESIM);
                        if (System.IO.File.Exists(dosyayolu))
                        {
                            System.IO.File.Delete(dosyayolu);
                        }
                    }

                    db.TBLHABERRESIM.RemoveRange(yaziresimToDelete);
                }

                // YAZI sil
                db.TBLHABER.Remove(yazi);

                // Değişiklikleri kaydet
                db.SaveChanges();

                return RedirectToAction("HaberYonetim");
            }
            else
            {
                TempData["hata"] = 1;
                return RedirectToAction("HaberYonetim");
            }


            //   var silinecekhaber = db.TBLHABER.Find(id);
            //     silinecekhaber.DURUM = false;
            //      db.SaveChanges();
            //     TempData["habersil"] = 1;
            //   return RedirectToAction("HaberYonetim");
        }

        public ActionResult YaziSil(int id)
        {
            // YAZI tablosundan ilgili YAZI bul
            var yazi = db.TBLYAZI.FirstOrDefault(x => x.YAZIID == id);

            if (yazi != null)
            {
                int yazidi = yazi.YAZIID;

                // YAZI kaydının kendi resim dosyasını sil
                if (!string.IsNullOrEmpty(yazi.RESIM))
                {
                    var anaResimYolu = Request.MapPath("~/Resimler/" + yazi.RESIM);
                    if (System.IO.File.Exists(anaResimYolu))
                    {
                        System.IO.File.Delete(anaResimYolu);
                    }
                }

                // YAZIID'ye göre yorumları bul
                var yaziyorumToDelete = db.TBLYORUM
                                            .Where(x => x.YAZIID == yazidi)
                                            .ToList();
                // YAZIID'ye göre resimleri bul
                var yaziresimToDelete = db.TBLYAZIRESIM
                                            .Where(x => x.YAZIID == yazidi)
                                            .ToList();

                // Yorumları sil
                if (yaziyorumToDelete.Any())
                {
                    db.TBLYORUM.RemoveRange(yaziyorumToDelete);
                }

                // Resimleri sil
                if (yaziresimToDelete.Any())
                {
                    foreach (var resim in yaziresimToDelete)
                    {
                        var dosyayolu = Request.MapPath("~/Resimler/" + resim.RESIM);
                        if (System.IO.File.Exists(dosyayolu))
                        {
                            System.IO.File.Delete(dosyayolu);
                        }
                    }

                    db.TBLYAZIRESIM.RemoveRange(yaziresimToDelete);
                }

                // YAZI sil
                db.TBLYAZI.Remove(yazi);

                // Değişiklikleri kaydet
                db.SaveChanges();

                return RedirectToAction("YaziYonetim");
            }
            else
            {
                TempData["hata"] = 1;
                return RedirectToAction("YaziYonetim");
            }

            //  var silinecekyazi = db.TBLYAZI.Find(id);
            //silinecekyazi.DURUM = false;
            // db.SaveChanges();
            // TempData["sil"] = 1;
            // return RedirectToAction("YaziYonetim");
        }

        public ActionResult AnaSayfaGetir()
        {
            var kayit = db.TBLANASAYFA.FirstOrDefault();
            return View("AnaSayfaGetir", kayit);

        }


        public ActionResult AnaSayfaKaydet(TBLANASAYFA a, HttpPostedFileBase RESIM)
        {
            var kayit = db.TBLANASAYFA.FirstOrDefault();
            if (RESIM != null)
            {
                //resim seçildiğine göre eski resmi resimler klaöründen silip yeni resmi klaöre ekler

                //klaöerden resmi sil
                var dosyayolu = Request.MapPath("~/AnaSayfaResimler" + kayit.RESIM);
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
                    var path = Path.Combine(Server.MapPath("~/AnaSayfaResimler"), filename); //resmi klasöre at

                    //bu resim eğer eni veya boyu 1000 pikselden büyükse resmi 1000px olacak şekilde küçültelim

                    WebImage rr = new WebImage(RESIM.InputStream); // resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) // o zaman yeniden ölçeklendir
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path); //klasöre eklediğini değiştir
                    kayit.RESIM = filename;

                }
                else
                {
                    return View();
                }

            }

            kayit.KUCUKBASLIK = a.KUCUKBASLIK;
            kayit.BUYUKBASLIK = a.BUYUKBASLIK;
            kayit.HAKKIMDAYAZI = a.HAKKIMDAYAZI;
            kayit.RESIMYAZI1 = a.RESIMYAZI1;
            kayit.RESIMYAZI2 = a.RESIMYAZI2;
            kayit.ADRES = a.ADRES;
            kayit.TELEFON = a.TELEFON;
            kayit.EPOSTA = a.EPOSTA;
            db.SaveChanges();
            TempData["anagun"] = 1;
            return RedirectToAction("YaziYonetim");
        }

        //////////////////////////////////////////////////////////////////////////////////////////////
        /*
        public ActionResult UrunGorselEkle(int id)
        {
            ViewBag.urunid = id;
            var urungorsel = db.TBLYAZIRESIM.Where(x => x.YAZIID == id).OrderByDescending(y=>y.ID).ToList();
            return View(urungorsel); 
        }  */

        public ActionResult GorselEkle(int id)
        {
            ViewBag.cuid = id;
            var yazigorselleri = db.TBLYAZIRESIM.Where(x => x.YAZIID == id).ToList();
            return View(yazigorselleri);
        }

        public ActionResult GorselKaydet(TBLYAZIRESIM yeni, HttpPostedFileBase RESIM)
        {
            TBLYAZIRESIM yk = new TBLYAZIRESIM();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adi ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/Resimler"), filename);//resmi klasöre at

                    //BU RESİM EĞER ENİ VEYA BOYU 1000PX DEN BÜYÜKSE RESMİ 1000PX OLACAK ŞEKİLDE KÜÇÜLTELİM
                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) //o zaman yeniden ölçeklendir 
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);//klasöre eklediğini değiştir
                    yk.RESIM = filename;
                }
                else
                {
                    return View();
                }
            }

            yk.BASLIK = yeni.BASLIK;
            yk.YAZIID = yeni.YAZIID;
            db.TBLYAZIRESIM.Add(yk);
            db.SaveChanges();
            TempData["ekle"] = 1; // mesaj penceresi için
            return RedirectToAction("GorselEkle/" + yk.YAZIID, "Admin");
        }

        public ActionResult GorselSil(int id)
        {

            var silinecekgorsel = db.TBLYAZIRESIM.Find(id);
            int gid = Convert.ToInt32(silinecekgorsel.YAZIID);
            // bu resim resimler klasöründen de silinmeli

            var dosyayolu = Request.MapPath("~/Resimler/" + silinecekgorsel.RESIM);
            if (System.IO.File.Exists(dosyayolu))
            {
                System.IO.File.Delete(dosyayolu);
            }

            db.TBLYAZIRESIM.Remove(silinecekgorsel);
            db.SaveChanges();
            TempData["sil"] = 1;
            return RedirectToAction("GorselEkle/" + gid, "Admin");
        }

        //////////////////////////////////////////////////////////////////


        public ActionResult HaberGorselEkle(int id)
        {
            ViewBag.suid = id;
            var habergorselleri = db.TBLHABERRESIM.Where(x => x.HABERID == id).ToList();
            return View(habergorselleri);
        }

        public ActionResult HaberGorselKaydet(TBLHABERRESIM yeni, HttpPostedFileBase RESIM)
        {
            TBLHABERRESIM yk = new TBLHABERRESIM();
            if (RESIM != null & RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//resim adi ve uzantısı
                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını alır
                    filename = Guid.NewGuid().ToString() + fi.Extension;//resmin adını benzersiz yap
                    var path = Path.Combine(Server.MapPath("~/HaberResimler"), filename);//resmi klasöre at

                    //BU RESİM EĞER ENİ VEYA BOYU 1000PX DEN BÜYÜKSE RESMİ 1000PX OLACAK ŞEKİLDE KÜÇÜLTELİM
                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi al
                    if (rr.Width > 1000 || rr.Height > 1000) //o zaman yeniden ölçeklendir 
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);//klasöre eklediğini değiştir
                    yk.RESIM = filename;
                }
                else
                {
                    return View();
                }
            }

            yk.BASLIK = yeni.BASLIK;
            yk.HABERID = yeni.HABERID;
            db.TBLHABERRESIM.Add(yk);
            db.SaveChanges();
            TempData["hekle"] = 1; // mesaj penceresi için
            return RedirectToAction("HaberGorselEkle/" + yk.HABERID, "Admin");
        }

        public ActionResult HaberGorselSil(int id)
        {

            var silinecekgorsel = db.TBLHABERRESIM.Find(id);
            int gid = Convert.ToInt32(silinecekgorsel.HABERID);
            // bu resim resimler klasöründen de silinmeli

            var dosyayolu = Request.MapPath("~/HaberResimler/" + silinecekgorsel.RESIM);
            if (System.IO.File.Exists(dosyayolu))
            {
                System.IO.File.Delete(dosyayolu);
            }

            db.TBLHABERRESIM.Remove(silinecekgorsel);
            db.SaveChanges();
            TempData["hgorselsil"] = 1;
            return RedirectToAction("HaberGorselEkle/" + gid, "Admin");
        }

    }
}