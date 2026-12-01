using System;
using System.Collections.Generic;
using System.Linq;

public interface IAyarlanabilir
{
    void AyarDegistir(int yeniDeger);
}
public abstract class Cihaz
{
    public string Kimlik { get; set; }
    public string Ad { get; set; }
    public bool Acikmi { get; set; }

    public Cihaz(string kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        Acikmi = false;
    }

    public virtual void Ac()
    {
        if (!Acikmi)
        {
            Acikmi=true;
            Console.WriteLine("acildi");
        }
        else
        {
            Console.WriteLine("zaten acik");

        }
    }

    public virtual void Kapat()
    {
        if (Acikmi)
        {
            Acikmi = false;
            Console.WriteLine("kapandi");
        }
        else
        {
            Console.WriteLine("zaten kapali");

        }
    }

    public abstract void BilgileriGoster();
}

public class Lamba : Cihaz, IAyarlanabilir
{
    private int parlaklik;
    public int Parlaklik
    {
        get { return parlaklik; }
        set {if (value>=1 && value <= 100)
            {
                parlaklik = value;
                Console.WriteLine($"Parlaklik degeri {value} olarak ayarlandi.");
            }
            else { Console.WriteLine("Parlaklik degeri 1-100 aralığında olmalidir."); }
                
            }
    }

    public Lamba(string kimlik,string ad):base(kimlik, ad)
    {
        parlaklik = 50;
    }

    public void AyarDegistir(int yeniDeger)
    {
        Parlaklik = yeniDeger;
    }
    public override void BilgileriGoster()
    {
        string durum;
        if (Acikmi) { durum = "Acik"; }
        else { durum = "Kapali"; }
        Console.Write($"Kimlik:{Kimlik},Ad:{Ad},Durum:{durum},Parlaklik:{parlaklik}");
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    private int hedefsicaklik;
    public int HedefSicaklik
    {
        get { return hedefsicaklik; }
        set
        {
            if (value >= 16 && value <= 30)
            {
                hedefsicaklik = value;
                Console.WriteLine($"Sicaklik degeri {value} olarak ayarlandi.");
            }
            else { Console.WriteLine("Sicaklik degeri 16-30 aralığında olmalidir."); }

        }
    }

    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        hedefsicaklik = 24;
    }

    public void AyarDegistir(int yeniDeger)
    {
        HedefSicaklik = yeniDeger;
    }
    public override void BilgileriGoster()
    {
        string durum;
        if (Acikmi) { durum = "Acik"; }
        else { durum = "Kapali"; }
        Console.Write($"Kimlik:{Kimlik},Ad:{Ad},Durum:{durum},Sicaklik:{hedefsicaklik}");
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik,string ad) : base(kimlik, ad)
    {

    }
    public override void BilgileriGoster()
    {
        string durum;
        if (Acikmi) { durum = "Acik"; }
        else { durum = "Kapali"; }
        Console.Write($"Kimlik:{Kimlik},Ad:{Ad},Durum:{durum}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        bool cikis = false;

        while (!cikis)
        {
            Console.WriteLine("\n---Akıllı Ev Sistemleri Menü---");
            Console.WriteLine("1.Cihazları Listele");
            Console.WriteLine("2.Cihaz Ekle");
            Console.WriteLine("3.Cihaz Ac");
            Console.WriteLine("4.Cihaz Kapat");
            Console.WriteLine("5.Cihaz Ayarla");
            Console.WriteLine("6. Cikis");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    CihazlariListele(cihazlar);
                    break;

                case "2":
                    CihazEkle(cihazlar);
                    break;
                case "3":
                    CihazIslem(cihazlar,true);
                    break;
                case "4":
                    CihazIslem(cihazlar,false);
                    break;
                case "5":
                    CihazAyarla(cihazlar);
                    break;
                case "6":
                    cikis = true;
                    Console.WriteLine("Cikis yapılıyor.");
                    break;
                default:
                    Console.WriteLine("Gecersiz secim.");
                    break;
            }

        }
    }


    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde cihaz yok.");
            return;
        }

        Console.WriteLine("--- Kayitli Cihazlar ---");
        foreach (var cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz Kimligi giriniz: ");
        string kimlik = Console.ReadLine();

        bool cihazVar = false;

        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                cihazVar = true;
                break;
            }
        }
        if (cihazVar)
        {
            Console.WriteLine("Bu cihaz zaten kayıtlı!");
            return;
        }

        Console.Write("Cihaz Adi giriniz: ");
        string ad = Console.ReadLine();

        Console.WriteLine("Hangi cihazi eklemek istiyorsunuz? (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
        string tipSecim = Console.ReadLine();

        Cihaz yeniCihaz = null;

        if (tipSecim == "1")
            yeniCihaz = new Lamba(kimlik, ad);
        else if (tipSecim == "2")
            yeniCihaz = new Klima(kimlik, ad);
        else if (tipSecim == "3")
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        else
            Console.WriteLine("Geçersiz cihaz tipi.");

        if (yeniCihaz != null)
        {
            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz eklendi.");
        }
    }

    static void CihazIslem(List<Cihaz> cihazlar, bool islemAc)
    {
        Console.Write("Cihaz Kimligini giriniz: ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = null;

        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
            {
                cihaz = c; 
                break; 
            }
        }
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi.");
        }
        else
        {
            if (islemAc)
                cihaz.Ac();
            else
                cihaz.Kapat();
        }
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz Kimligini giriniz: ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = null;

        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
            {
                cihaz = c;
                break;
            }
        }

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi.");
            return;
        }

        if (!(cihaz is IAyarlanabilir ayarlanabilirCihaz))
        {
            Console.WriteLine("Ayarlanabilir bir cihaz değil.");
            return;
        }

        if (!cihaz.Acikmi)
        {
            Console.WriteLine("Kapali cihaz ayarlanamaz.");
            return;
        }

        if (cihaz is Lamba)
        {
            Console.Write("Parlaklik degerini giriniz: ");
        }
        else if (cihaz is Klima)
        {
            Console.Write("Hedef sıcaklik degerini giriniz: ");
        }


        string girilenMetin = Console.ReadLine();
        int yeniDeger;
        bool donusturme = int.TryParse(girilenMetin, out yeniDeger);

        if (donusturme == true)
        {
            ayarlanabilirCihaz.AyarDegistir(yeniDeger);
        }
        else
        {
            Console.WriteLine("Gecerli bir sayi giriniz.");
        }
    }
}

