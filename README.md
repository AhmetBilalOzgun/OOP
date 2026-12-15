# Akıllı Ev Simülatörü

OOP dersi için haftalık olarak geliştirdiğim konsol uygulaması. Evdeki cihazları (lamba, klima, güvenlik sistemi) menüden yönetmeyi, hazır senaryolar çalıştırmayı ve yapılan işlemleri bir dosyada tutmayı sağlıyor.

## Dosyalar

- `bildirim_sistemi.cs` - Hafta 3 sürümü
- `otomasyon_senaryolari.cs` - Hafta 4, final sürüm

## Projenin Amacı

Cihazları tek tek yönetmenin yanında sık yapılan işlemleri tek bir senaryo ile yapabilmek ve önemli işlemlerin geçmişini saklamak. Bunu yaparken derste gördüğümüz OOP kavramlarını ve SOLID prensiplerini kullanmak.

## Temel Özellikler

- Cihaz ekleme, listeleme, açma ve kapatma
- Lamba parlaklığı (0-100) ve klima sıcaklığı (16-30) ayarlama
- Her işlemden sonra konsola bildirim
- Evden Çıkış senaryosu: lambalar ve klimalar kapanır, güvenlik sistemi açılır
- Gece senaryosu: lambalar kapanır, açık klimalar 22 dereceye ayarlanır, güvenlik sistemi açılır
- Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri `islem_gecmisi.txt` dosyasına eklenir. Program kapatılıp açıldığında eski kayıtlar silinmez.
- Hatalı girişlerde (olmayan cihaz, aynı ID, geçersiz değer, kapalı cihazı ayarlama, harf girilmesi vb.) program kapanmaz, hata mesajı gösterip devam eder.

## Kullanılan OOP Kavramları

- Abstraction: `Cihaz` abstract sınıfı ve `IAyarlanabilir`, `ISenaryo`, `IBildirimServisi`, `IKayitServisi` interface'leri
- Encapsulation: `AcikMi`, `Parlaklik`, `Sicaklik` dışarıdan doğrudan değiştirilemez (`private set`), sadece metotlarla değişir.
- Inheritance: `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türer.
- Polymorphism: `BilgileriGoster()` ve `CihazTuru()` alt sınıflarda override edilir. Senaryolar `ISenaryo` üzerinden çalıştırılır.

## Kullanılan SOLID Prensipleri

- Single Responsibility: Dosya işlemleri sadece `DosyaKayitServisi`, bildirimler sadece `KonsolBildirimServisi` içinde. Cihaz sınıfları dosyaya yazmaz.
- Open/Closed: Yeni bir senaryo için `ISenaryo`'yu uygulayan bir sınıf yazıp listeye eklemek yeterli, `CihazYoneticisi` değişmiyor.
- Liskov Substitution: Bütün cihazlar `Cihaz`, bütün senaryolar `ISenaryo` olarak kullanılabiliyor.
- Interface Segregation: Ayarlama özelliği ayrı bir interface'te (`IAyarlanabilir`). Ayarlanamayan güvenlik sistemi bu interface'i uygulamıyor.
- Dependency Inversion: `CihazYoneticisi` bildirim ve kayıt servislerini interface olarak constructor'dan alıyor, hangi sınıfların kullanılacağı `Main` içinde belirleniyor.

## Programın Çalıştırılması

.NET 10 SDK kurulu olmalı. Proje klasöründe:

```
dotnet run otomasyon_senaryolari.cs
```

Visual Studio veya Rider ile çalıştırmak için yeni bir Console App oluşturup `Program.cs` içeriğini `otomasyon_senaryolari.cs` ile değiştirmek yeterli.

`islem_gecmisi.txt` programın çalıştırıldığı klasörde oluşur.

Menü:

```
1 - Cihazlari Listele
2 - Cihaz Ekle
3 - Cihaz Ac
4 - Cihaz Kapat
5 - Cihaz Ayarla
6 - Senaryo Calistir
7 - Islem Gecmisini Goster
0 - Cikis
```
