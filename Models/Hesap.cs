using System;
using hesap.vadeli;
using hesap.vadesiz;
using BCrypt.Net;

public abstract class Hesap
{
    public int Id { get; set; }
    public string HesapNo { get; set; }
    public string Password { get; set; }
    public double Bakiye { get; set; }

    public abstract void ParaCek(double miktar);

    public virtual void ParaYatir(double miktar)
    {
        Bakiye = Bakiye + miktar;
        Console.WriteLine($"{miktar} TL para yatırma işlemi gerçekleştirildi. Hesabınızda güncel olarak {Bakiye} TL bulunmaktadır.");
    }

    public static string HashPassword(string plainPassword)
    {
        return BCrypt.Net.BCrypt.HashPassword(plainPassword);
    }

    public static bool VerifyPassword(string plainPassword, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
    }
}
