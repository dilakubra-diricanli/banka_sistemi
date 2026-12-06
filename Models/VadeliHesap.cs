namespace hesap.vadeli;

public class Vadeli : Hesap
{
    public override void ParaCek(double miktar)
    {
        Console.WriteLine("Vadeli hesap para çekme işlemi için kontrol yapılıyor");

        try
        {
            Console.WriteLine("Vade tarihini giriniz:");
            DateTime vade_tarihi = DateTime.Parse(Console.ReadLine());
            DateTime bugun = DateTime.Today;

            if (bugun < vade_tarihi)
            {
                Console.WriteLine("Vade tarihi gelmedi, para çekme işlemi gerçekleştirilemiyor.");
            }
            else if (Bakiye < miktar)
            {
                Console.WriteLine("Para çekme işlemi yapılamaz, bakiyeniz yetersiz.");
            }
            else
            {
                Console.WriteLine("Vade tarihi geldi, para çekebilirsiniz");

                Bakiye = Bakiye - miktar;
                Console.WriteLine($"{miktar} TL çekildi, hesabınızda kalan güncel miktar: {Bakiye}");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Geçersiz tarih girişi yaptınız");
            Console.WriteLine($"Sistemsel mesaj: {e.Message}");
            Console.WriteLine("devam edebilmek için tarihi lütfen xx.xx.xxxx formatında giriniz");
        }
    }
}
