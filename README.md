# 🛒 A101 E-Ticaret Klonu (ASP.NET MVC)

Resmi A101 sayfası değildir!!! Bu proje eğitim amaçlı geliştirilmiştir.

Bu proje, A101 perakende zincirinin e-ticaret süreçlerini simüle etmek amacıyla, **ASP.NET MVC (Model-View-Controller)** mimarisi kullanılarak geliştirilmiş bir web projesidir. 

## 🛠️ Kullanılan Teknolojiler

Bu proje, endüstri standartlarına uygun Microsoft teknolojileri ile geliştirilmiştir:

* **Mimari:** MVC (Model-View-Controller)
* **Backend:** ASP.NET Web Application (C#)
* **Frontend:** HTML5, CSS3, JavaScript, Bootstrap (Grid System & Components)
* **Veritabanı:** MSSQL (Microsoft SQL Server)
* **Veri Erişimi:** Entity Framework / ADO.NET *(Hangisini kullandıysanız buraya yazın)*
* **Geliştirme Ortamı (IDE):** Visual Studio 2022

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel makinenizde (Localhost) çalıştırmak için aşağıdaki adımları izleyin:

1.  **Projeyi İndirin:**
    Repoyu ZIP olarak indirip çıkarın.
    
3.  **Projeyi Açın:**
    `A101 WEB.sln` dosyasını **Visual Studio 2022** ile açın.

4.  **Veritabanı Yapılandırması (Önemli!):**
    * MSSQL Server'ınızda veritabanını aktarın (`A101WEB.bak`).
    * Projedeki `Web.config` dosyasını açın.
    * `connectionStrings` etiketi içindeki veritabanı bağlantı yolunu (Connection String) kendi yerel SQL sunucunuza göre güncelleyin.

5.  **Çalıştırın:**
    Visual Studio'da `CTRL + F5` tuşlarına basarak projeyi tarayıcıda başlatın.

## 📂 Proje Mimarisi (MVC)

* **Model:** Veritabanı tablolarına karşılık gelen sınıflar (Ürün, Kategori, Kullanıcı vb.).
* **View:** Kullanıcıya gösterilen .cshtml (Razor View) sayfaları.
* **Controller:** Gelen istekleri (Request) karşılayan, iş mantığını çalıştıran ve veriyi View'a gönderen C# sınıfları.


## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

---
💻 **AYASCELL** tarafından Visual Studio 2022 ile geliştirilmiştir.
