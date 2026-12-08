# Akıllı Ev Simülatörü - Hafta 3

Bu proje, C# ile geliştirilmiş, nesne yönelimli programlama (OOP) ve SOLID prensiplerine uygun bir akıllı ev cihaz yönetimi simülasyonudur. 3. hafta güncellemeleriyle sisteme cihaz yönetimi ve bildirim servisi eklenmiştir.

## Hafta 3 Soruları ve Cevapları

* **Cihaz Yöneticisi neden oluşturuldu?**
  Tek Sorumluluk Prensibi (SRP) gereği oluşturuldu. `Program` sınıfı sadece menü işlemlerine odaklanırken, cihazların (ekleme, arama, açma/kapatma) yönetim iş yükü ayrı bir sınıfa devredilerek kod karmaşası önlendi.
* **Cihaz Yöneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?**
  Bağımlılıkları Tersine Çevirme (DIP) ve Açık/Kapalı (OCP) prensipleri gereğidir. İleride SMS veya E-posta gibi farklı bildirim yöntemleri eklendiğinde `CihazYoneticisi` kodunu değiştirmeden sistemi genişletebilmek için somut sınıfa değil, `IBildirimServisi` arayüzüne bağlanmıştır.
* **Bildirim servisi neden constructor üzerinden verilmektedir?**
  Bağımlılık Enjeksiyonu (Dependency Injection) uygulamak içindir. Sınıf kendi içinde nesne üretirse (sıkı bağlılık) esnekliği kaybolur. Servisi dışarıdan alarak, kodda değişiklik yapmadan farklı bildirim servislerinin (veya test mock'larının) kullanılabilmesi sağlanmıştır.

## Kullanılan SOLID Prensipleri ve Amaçları

* **SRP (Single Responsibility Principle - Tek Sorumluluk):** Sınıfların görevleri ayrıştırıldı. `CihazYoneticisi` sadece cihazları yönetir, `KonsolBildirimServisi` sadece bildirim gönderir.
* **OCP (Open/Closed Principle - Açık/Kapalı):** Sistem yeni bildirim türleri eklemeye (gelişime) açık, var olan `CihazYoneticisi` kodunu değiştirmeye kapalı hale getirildi.
* **DIP (Dependency Inversion Principle - Bağımlılıkları Tersine Çevirme):** Üst seviye modül olan `CihazYoneticisi`, alt seviye modül olan `KonsolBildirimServisi`'ne değil, `IBildirimServisi` soyutlamasına bağımlı kılındı.[cite: 2, 5]
