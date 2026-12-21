<div align="center">

# Ödev Dağıtım Portalı

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-Realtime-0078D4?style=flat-square)

</div>

## ✨ Genel Özellikler

- **Admin Paneli:** Kullanıcı, rol, sınıf ve ödev yönetimi, teslimleri görüntüleme ve SignalR ile anlık güncellemeler.
- **Öğretmen Paneli:** Sınıf oluşturma/düzenleme, sınıfa öğrenci ekleme, tüm sınıfa veya kişiye özel ödev ve dosya dağıtma, teslim edilen ödevleri inceleme.
- **Öğrenci Paneli:** Kayıtlı sınıfları ve ödevleri görüntüleme, son teslim tarihi takibi, dosya indirme ve ödev teslim etme.

## ℹ️ Proje Hakkında

Bu proje, **İnternet Programcılığı** dersi için geliştirilmiş rol tabanlı (Admin, Öğretmen, Öğrenci) bir **ASP.NET Core MVC** uygulamasıdır.

- Veritabanı olarak **SQL Server** kullanılmıştır.
- **Code-First** yaklaşımı ve **Repository Pattern** ile geliştirilmiştir.
- Kimlik doğrulama ve yetkilendirme **Cookie Authentication** ve `[Authorize]` ile sağlanmıştır.
- Arayüzde **Bootstrap, jQuery, AJAX** ve gerçek zamanlı iletişim için **SignalR** kullanılmıştır.
