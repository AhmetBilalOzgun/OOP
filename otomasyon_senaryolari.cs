// Akıllı Ev Simülatörü - Hafta 4 (Otomasyon Senaryoları ve Final Sürüm)

using System;
using System.Collections.Generic;
using System.IO;


// BİLDİRİM SERVİSİ

interface IBildirimServisi
{
    void Gonder(string mesaj);
}


class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine("[BILDIRIM] " + mesaj);
    }
}


// DOSYA KAYIT SERVİSİ

// Dosya işlemleri cihaz sınıflarının içinde yapılmıyor.
// Kayıt tutma ve geçmişi okuma işi sadece bu sınıfa ait.
interface IKayitServisi
{
    void Kaydet(string islem);

    string[] GecmisiOku();
}


class DosyaKayitServisi : IKayitServisi
{
    private string dosyaAdi;


    public DosyaKayitServisi(string dosyaAdi)
    {
        this.dosyaAdi = dosyaAdi;
    }


    public void Kaydet(string islem)
    {
        string satir = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} - {islem}";

        // Dosya yoksa oluşturulur.
        // Dosya varsa yeni kayıt sonuna eklenir, eski kayıtlar silinmez.
        File.AppendAllText(dosyaAdi, satir + Environment.NewLine);
    }


    public string[] GecmisiOku()
    {
        // Henüz hiç kayıt yapılmadıysa dosya oluşmamış olabilir.
        if (!File.Exists(dosyaAdi))
        {
            return new string[0];
        }

        return File.ReadAllLines(dosyaAdi);
    }
}


// CİHAZLAR

interface IAyarlanabilir
{
    void Ayarla(int deger);

    string AyarBilgisi();
}


abstract class Cihaz
{
    public int Id { get; }

    public string Ad { get; }

    public bool AcikMi { get; private set; }


    protected Cihaz(int id, string ad)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "Cihaz numarasi sifirdan buyuk olmalidir."
            );
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new ArgumentException(
                "Cihaz adi bos olamaz."
            );
        }

        Id = id;
        Ad = ad;
        AcikMi = false;
    }


    public abstract string CihazTuru();


    public void Ac()
    {
        AcikMi = true;
    }


    public void Kapat()
    {
        AcikMi = false;
    }


    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Acik" : "Kapali";

        Console.WriteLine(
            $"[{Id}] {Ad} - Tur: {CihazTuru()} - Durum: {durum}"
        );
    }
}


class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }


    public Lamba(int id, string ad)
        : base(id, ad)
    {
        Parlaklik = 100;
    }


    public override string CihazTuru()
    {
        return "Lamba";
    }


    public void Ayarla(int deger)
    {
        if (deger < 0 || deger > 100)
        {
            throw new ArgumentException(
                "Parlaklik 0 ile 100 arasinda olmalidir."
            );
        }

        Parlaklik = deger;
    }


    public string AyarBilgisi()
    {
        return $"parlakligi %{Parlaklik} olarak ayarlandi";
    }


    public override void BilgileriGoster()
    {
        base.BilgileriGoster();

        Console.WriteLine($"    Parlaklik: %{Parlaklik}");
    }
}


class Klima : Cihaz, IAyarlanabilir
{
    public int Sicaklik { get; private set; }


    public Klima(int id, string ad)
        : base(id, ad)
    {
        Sicaklik = 24;
    }


    public override string CihazTuru()
    {
        return "Klima";
    }


    public void Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            throw new ArgumentException(
                "Sicaklik 16 ile 30 arasinda olmalidir."
            );
        }

        Sicaklik = deger;
    }


    public string AyarBilgisi()
    {
        return $"{Sicaklik} dereceye ayarlandi";
    }


    public override void BilgileriGoster()
    {
        base.BilgileriGoster();

        Console.WriteLine($"    Sicaklik: {Sicaklik} derece");
    }
}


class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int id, string ad)
        : base(id, ad)
    {
    }


    public override string CihazTuru()
    {
        return "Guvenlik Sistemi";
    }
}


// SENARYOLAR

// Program hangi senaryonun çalıştığını bilmiyor.
// Bütün senaryolar ISenaryo üzerinden çalıştırılıyor.
interface ISenaryo
{
    string Ad { get; }

    void Calistir(List<Cihaz> cihazlar);
}


class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Cikis";


    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba || cihaz is Klima)
            {
                cihaz.Kapat();
            }
            else if (cihaz is GuvenlikSistemi)
            {
                cihaz.Ac();
            }
        }
    }
}


class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece";


    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba)
            {
                cihaz.Kapat();
            }
            else if (cihaz is Klima klima)
            {
                // Gece klima kapatılmıyor, açıksa uyku sıcaklığına alınıyor.
                if (klima.AcikMi)
                {
                    klima.Ayarla(22);
                }
            }
            else if (cihaz is GuvenlikSistemi)
            {
                cihaz.Ac();
            }
        }
    }
}


// CİHAZ YÖNETİCİSİ

class CihazYoneticisi
{
    private List<Cihaz> cihazlar;

    private IBildirimServisi bildirimServisi;

    private IKayitServisi kayitServisi;


    // Bildirim ve kayıt servisleri dışarıdan veriliyor.
    public CihazYoneticisi(
        IBildirimServisi bildirimServisi,
        IKayitServisi kayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;

        cihazlar = new List<Cihaz>();
    }


    public void CihazEkle(Cihaz cihaz)
    {
        foreach (Cihaz kayitliCihaz in cihazlar)
        {
            if (kayitliCihaz.Id == cihaz.Id)
            {
                throw new ArgumentException(
                    $"{cihaz.Id} numarali cihaz zaten kayitli."
                );
            }
        }

        cihazlar.Add(cihaz);

        string mesaj = $"{cihaz.Ad} ({cihaz.CihazTuru()}) eklendi.";

        bildirimServisi.Gonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }


    public Cihaz CihazBul(int id)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Id == id)
            {
                return cihaz;
            }
        }

        throw new ArgumentException(
            $"{id} numarali cihaz bulunamadi."
        );
    }


    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }


    public void CihazAc(int id)
    {
        Cihaz cihaz = CihazBul(id);

        if (cihaz.AcikMi)
        {
            throw new InvalidOperationException(
                $"{cihaz.Ad} zaten acik."
            );
        }

        cihaz.Ac();

        string mesaj = $"{cihaz.Ad} acildi.";

        bildirimServisi.Gonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }


    public void CihazKapat(int id)
    {
        Cihaz cihaz = CihazBul(id);

        if (!cihaz.AcikMi)
        {
            throw new InvalidOperationException(
                $"{cihaz.Ad} zaten kapali."
            );
        }

        cihaz.Kapat();

        string mesaj = $"{cihaz.Ad} kapatildi.";

        bildirimServisi.Gonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }


    public void CihazAyarla(int id, int deger)
    {
        Cihaz cihaz = CihazBul(id);

        if (cihaz is IAyarlanabilir ayarlanabilir)
        {
            if (!cihaz.AcikMi)
            {
                throw new InvalidOperationException(
                    $"{cihaz.Ad} kapali. Ayarlamak icin once cihazi aciniz."
                );
            }

            ayarlanabilir.Ayarla(deger);

            string mesaj = $"{cihaz.Ad} {ayarlanabilir.AyarBilgisi()}.";

            bildirimServisi.Gonder(mesaj);
            kayitServisi.Kaydet(mesaj);
        }
        else
        {
            throw new InvalidOperationException(
                $"{cihaz.Ad} ayarlanabilir bir cihaz degil."
            );
        }
    }


    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(cihazlar);

        string mesaj = $"{senaryo.Ad} senaryosu calistirildi.";

        bildirimServisi.Gonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }
}


// PROGRAM

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();

        IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");

        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);


        List<ISenaryo> senaryolar = new List<ISenaryo>();

        senaryolar.Add(new EvdenCikisSenaryosu());
        senaryolar.Add(new GeceSenaryosu());


        bool devam = true;

        while (devam)
        {
            MenuyuGoster();

            string secim = Console.ReadLine() ?? "";

            Console.WriteLine();

            try
            {
                if (secim == "1")
                {
                    yonetici.CihazlariListele();
                }
                else if (secim == "2")
                {
                    CihazEkle(yonetici);
                }
                else if (secim == "3")
                {
                    yonetici.CihazAc(SayiOku("Cihaz ID: "));
                }
                else if (secim == "4")
                {
                    yonetici.CihazKapat(SayiOku("Cihaz ID: "));
                }
                else if (secim == "5")
                {
                    int id = SayiOku("Cihaz ID: ");
                    int deger = SayiOku("Yeni deger (Lamba: 0-100 parlaklik, Klima: 16-30 derece): ");
                    yonetici.CihazAyarla(id, deger);
                }
                else if (secim == "6")
                {
                    SenaryoCalistir(yonetici, senaryolar);
                }
                else if (secim == "7")
                {
                    IslemGecmisiniGoster(kayitServisi);
                }
                else if (secim == "0")
                {
                    devam = false;
                }
                else
                {
                    Console.WriteLine("Gecersiz secim.");
                }
            }
            catch (ArgumentException hata)
            {
                Console.WriteLine("VERI HATASI: " + hata.Message);
            }
            catch (InvalidOperationException hata)
            {
                Console.WriteLine("ISLEM HATASI: " + hata.Message);
            }
            catch (IOException hata)
            {
                Console.WriteLine("DOSYA HATASI: " + hata.Message);
            }
            catch (Exception hata)
            {
                Console.WriteLine("BEKLENMEYEN HATA: " + hata.Message);
            }

            Console.WriteLine();
        }

        Console.WriteLine("Program sona erdi.");
    }


    static void MenuyuGoster()
    {
        Console.WriteLine("===== AKILLI EV =====");
        Console.WriteLine("1 - Cihazlari Listele");
        Console.WriteLine("2 - Cihaz Ekle");
        Console.WriteLine("3 - Cihaz Ac");
        Console.WriteLine("4 - Cihaz Kapat");
        Console.WriteLine("5 - Cihaz Ayarla");
        Console.WriteLine("6 - Senaryo Calistir");
        Console.WriteLine("7 - Islem Gecmisini Goster");
        Console.WriteLine("0 - Cikis");
        Console.Write("Seciminiz: ");
    }


    static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.WriteLine("Cihaz turu: 1) Lamba  2) Klima  3) Guvenlik Sistemi");
        Console.Write("Tur: ");
        string tur = Console.ReadLine() ?? "";

        int id = SayiOku("Cihaz ID: ");

        Console.Write("Cihaz adi: ");
        string ad = Console.ReadLine() ?? "";

        Cihaz cihaz;

        if (tur == "1")
        {
            cihaz = new Lamba(id, ad);
        }
        else if (tur == "2")
        {
            cihaz = new Klima(id, ad);
        }
        else if (tur == "3")
        {
            cihaz = new GuvenlikSistemi(id, ad);
        }
        else
        {
            throw new ArgumentException("Gecersiz cihaz turu.");
        }

        yonetici.CihazEkle(cihaz);
    }


    static void SenaryoCalistir(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
    {
        Console.WriteLine("Senaryolar:");

        for (int i = 0; i < senaryolar.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
        }

        int secim = SayiOku("Senaryo secimi: ");

        if (secim < 1 || secim > senaryolar.Count)
        {
            throw new ArgumentException("Gecersiz senaryo secimi.");
        }

        yonetici.SenaryoCalistir(senaryolar[secim - 1]);
    }


    static void IslemGecmisiniGoster(IKayitServisi kayitServisi)
    {
        string[] kayitlar = kayitServisi.GecmisiOku();

        if (kayitlar.Length == 0)
        {
            Console.WriteLine("Henuz kayit bulunmamaktadir.");
            return;
        }

        Console.WriteLine("===== ISLEM GECMISI =====");

        foreach (string kayit in kayitlar)
        {
            Console.WriteLine(kayit);
        }
    }


    static int SayiOku(string mesaj)
    {
        Console.Write(mesaj);

        string giris = Console.ReadLine() ?? "";

        if (!int.TryParse(giris, out int sayi))
        {
            throw new ArgumentException(
                "Lutfen gecerli bir sayi giriniz."
            );
        }

        return sayi;
    }
}
