using System;
using System.Linq;
using hesap.vadeli;
using hesap.vadesiz;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

class Program
{
    public static void Main(string[] args)
    {

 
        using (var db = new BankaDbContext())
        {
            db.Database.Migrate();

            Console.WriteLine("1) Giriş Yap  2) Yeni Hesap Aç");
            int secim = SafeParseInt("Seçiminiz: ");

            Hesap aktifHesap = null;

            if (secim == 1)
            {
                aktifHesap = Login(db);
                if (aktifHesap == null)
                {
                    Console.WriteLine("Hesap numarası veya şifre hatalı.");
                    Environment.Exit(0);
                }
                Console.WriteLine($"Hoş geldiniz, {aktifHesap.HesapNo}. Güncel bakiyeniz: {aktifHesap.Bakiye} TL");
            }
            else if (secim == 2)
            {
                aktifHesap = Register(db);
                Console.WriteLine($"Hesabınız oluşturuldu. Hesap No: {aktifHesap.HesapNo}");
            }
            else
            {
                Console.WriteLine("Geçersiz seçim.");
                Environment.Exit(0);
            }

            Console.WriteLine("Lütfen yapılacak işlemi tuşlayın: 1) Para Çek  2) Para Yatır");
            int islem = SafeParseInt("İşlem: ");

            if (islem == 1)
            {
                double miktar = SafeParseDouble("Çekmek istediğiniz miktar: ");
                aktifHesap.ParaCek(miktar);
            }
            else if (islem == 2)
            {
                double miktar = SafeParseDouble("Yatırmak istediğiniz miktar: ");
                aktifHesap.ParaYatir(miktar);
            }
            else
            {
                Console.WriteLine("Geçersiz işlem, hesap üzerinde değişiklik yapılmadı.");
            }

            db.SaveChanges();
            Console.WriteLine($"İşlem tamamlandı. Güncel bakiyeniz: {aktifHesap.Bakiye} TL");
        }
    }

    static Hesap Login(BankaDbContext db)
    {
        Console.WriteLine("Hesap numaranızı giriniz:");
        string hesapNo = Console.ReadLine();
        Console.WriteLine("Şifrenizi giriniz:");
        string sifre = Console.ReadLine();

        var vadeliHesap = db.Vadeliler.FirstOrDefault(h => h.HesapNo == hesapNo);
        if (vadeliHesap != null && Hesap.VerifyPassword(sifre, vadeliHesap.Password))
            return vadeliHesap;

        var vadesizHesap = db.Vadesizler.FirstOrDefault(h => h.HesapNo == hesapNo);
        if (vadesizHesap != null && Hesap.VerifyPassword(sifre, vadesizHesap.Password))
            return vadesizHesap;

        return null;
    }

    static Hesap Register(BankaDbContext db)
    {
        Console.WriteLine("Hesap numarası belirleyin:");
        string hesapNo = Console.ReadLine();

        Console.WriteLine("Şifre belirleyin:");
        string sifre = Console.ReadLine();
        string hash = Hesap.HashPassword(sifre);

        double bakiye = SafeParseDouble("Başlangıç bakiyesi: ");

        Console.WriteLine("Hesap türü: 1) Vadeli  2) Vadesiz");
        int tur = SafeParseInt("Tür: ");

        Hesap yeni = tur == 1 ? new Vadeli() : new Vadesiz();
        yeni.HesapNo = hesapNo;
        yeni.Password = hash;
        yeni.Bakiye = bakiye;

        if (yeni is Vadeli v) db.Vadeliler.Add(v);
        else if (yeni is Vadesiz vs) db.Vadesizler.Add(vs);

        db.SaveChanges();
        return yeni;
    }

    static int SafeParseInt(string mesaj)
    {
        Console.WriteLine(mesaj);
        return int.TryParse(Console.ReadLine(), out int deger) ? deger : -1;
    }

    static double SafeParseDouble(string mesaj)
    {
        Console.WriteLine(mesaj);
        return double.TryParse(Console.ReadLine(), out double deger) ? deger : -1;
    }
}
