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
            }
            else { Console.WriteLine("parlaklik degeri 1-100 aralığında olmalidir."); }
                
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
            }
            else { Console.WriteLine("sicaklik degeri 16-30 aralığında olmalidir."); }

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
/*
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
                    CihazAc(cihazlar);
                    break;
                case "4":
                    CihazKapat(cihazlar);
                    break;
                case "5":
                    CihazAyarla(cihazlar);
                    break;
                case "6":
                    cikis = true;
                    Console.WriteLine("Cikis yapılıyor.");
                default:
                    Console.WriteLine("Gecersiz secim.");
            }

        }
    }
}

static void CihazlariListele(List<Cihaz> cihazlar)
{

}

*/