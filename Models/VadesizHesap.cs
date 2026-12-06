namespace hesap.vadesiz;

public class Vadesiz : Hesap
{
    public override void ParaCek(double miktar)
    {
        Console.WriteLine("Vadesiz hesaptan para çekme işlemi yükleniyor.");

        if (Bakiye == 0 || Bakiye < miktar)
        {
            Console.WriteLine("Para çekme işlemi yapılamaz, bakiyeniz yetersiz");
        }
        else
        {
            Console.WriteLine("Para çekme işlemi gerçekleştiriliyor");
            double kesilen_para = miktar * 0.05;

            Bakiye = Bakiye - (miktar + kesilen_para);

            Console.WriteLine($"{miktar} TL para çekildi, hesabınızda güncel olarak {Bakiye} TL bulunmaktadır.");
        }
    }
}
