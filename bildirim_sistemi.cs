using System;
using System.Collections.Generic;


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


class CihazYoneticisi
{
    private List<Cihaz> cihazlar;

    private IBildirimServisi bildirimServisi;

    private int sonrakiId;


    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;

        cihazlar = new List<Cihaz>();

        sonrakiId = 1;
    }


    public int YeniIdAl()
    {
        int id = sonrakiId;
        sonrakiId++;
        return id;
    }


    public void CihazEkle(Cihaz cihaz)
    {
        cihazlar.Add(cihaz);

        bildirimServisi.Gonder($"{cihaz.Ad} eklendi.");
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

        bildirimServisi.Gonder($"{cihaz.Ad} acildi.");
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

        bildirimServisi.Gonder($"{cihaz.Ad} kapatildi.");
    }


    public void CihazAyarla(int id, int deger)
    {
        Cihaz cihaz = CihazBul(id);

        if (cihaz is IAyarlanabilir ayarlanabilir)
        {
            ayarlanabilir.Ayarla(deger);

            bildirimServisi.Gonder($"{cihaz.Ad} {ayarlanabilir.AyarBilgisi()}.");
        }
        else
        {
            throw new InvalidOperationException(
                $"{cihaz.Ad} ayarlanabilir bir cihaz degil."
            );
        }
    }
}


class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();

        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        bool devam = true;

        while (devam)
        {
            MenuyuGoster();

            string secim = Console.ReadLine();

            Console.WriteLine();

            try
            {
                if (secim == "1")
                {
                    CihazEkle(yonetici);
                }
                else if (secim == "2")
                {
                    yonetici.CihazlariListele();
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
        Console.WriteLine("1. Cihaz Ekle");
        Console.WriteLine("2. Cihazlari Listele");
        Console.WriteLine("3. Cihaz Ac");
        Console.WriteLine("4. Cihaz Kapat");
        Console.WriteLine("5. Cihaz Ayarla");
        Console.WriteLine("0. Cikis");
        Console.Write("Seciminiz: ");
    }


    static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.WriteLine("Cihaz turu: 1) Lamba  2) Klima  3) Guvenlik Sistemi");
        Console.Write("Tur: ");
        string tur = Console.ReadLine();

        Console.Write("Cihaz adi: ");
        string ad = Console.ReadLine();

        Cihaz cihaz;

        if (tur == "1")
        {
            cihaz = new Lamba(yonetici.YeniIdAl(), ad);
        }
        else if (tur == "2")
        {
            cihaz = new Klima(yonetici.YeniIdAl(), ad);
        }
        else if (tur == "3")
        {
            cihaz = new GuvenlikSistemi(yonetici.YeniIdAl(), ad);
        }
        else
        {
            throw new ArgumentException("Gecersiz cihaz turu.");
        }

        yonetici.CihazEkle(cihaz);
    }


    static int SayiOku(string mesaj)
    {
        Console.Write(mesaj);

        return int.Parse(Console.ReadLine());
    }
}
