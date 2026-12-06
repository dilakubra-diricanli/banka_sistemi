# Banka Sistemi

C# ve Entity Framework Core ile yazılmış, konsolda çalışan basit bir banka hesap yönetim uygulaması. Bu projeyi nesne yönelimli programlamayı (soyut sınıf, kalıtım, çok biçimlilik), hata yönetimini ve EF Core ile veritabanı işlemlerini öğrenmek için geliştirdim.

## Özellikler

- Yeni hesap açma (vadeli / vadesiz)
- Hesap numarası ve şifre ile giriş
- Şifrelerin BCrypt ile hash'lenerek saklanması (veritabanında düz metin şifre tutulmaz)
- Para yatırma ve para çekme
  - **Vadesiz hesap:** Çekilen tutar üzerinden %5 kesinti yapılır.
  - **Vadeli hesap:** Vade tarihi gelmeden para çekilemez.
- EF Core migration'larıyla SQL Server veritabanı

## Kullanılan Teknolojiler

- .NET 10 / C#
- Entity Framework Core 10 (SQL Server)
- BCrypt.Net-Next

## Proje Yapısı

```
├── Program.cs              # Giriş noktası, menü ve kullanıcı etkileşimi
├── Data/
│   └── BankaDbContext.cs   # EF Core DbContext
├── Models/
│   ├── Hesap.cs            # Soyut (abstract) temel sınıf
│   ├── VadeliHesap.cs      # Vadeli hesap
│   └── VadesizHesap.cs     # Vadesiz hesap
└── Migrations/             # EF Core migration dosyaları
```

## Kurulum ve Çalıştırma

Gereksinimler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server (Express, Developer veya LocalDB).

1. `Data/BankaDbContext.cs` içindeki bağlantı cümlesini kendi SQL Server örneğinize göre düzenleyin:
   ```csharp
   optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=BankaSistemiDb;Trusted_Connection=True;TrustServerCertificate=True");
   ```
2. Proje klasöründe uygulamayı çalıştırın. Veritabanı ve tablolar ilk çalıştırmada migration'larla otomatik olarak oluşturulur.
   ```bash
   dotnet run
   ```

## Örnek Kullanım

```
1) Giriş Yap  2) Yeni Hesap Aç
Seçiminiz: 2
Hesap numarası belirleyin: 1001
Şifre belirleyin: ****
Başlangıç bakiyesi: 500
Hesap türü: 1) Vadeli  2) Vadesiz
Tür: 2
Hesabınız oluşturuldu. Hesap No: 1001
```

---

## Geliştirme Süreci ve Öğrendiklerim

Projeyi geliştirirken aldığım notların düzenlenmiş hali.

### 1. Projenin Başlangıcı

- Projeyi `dotnet new console` komutuyla bir konsol uygulaması şablonu olarak başlattım.
- İlk olarak `Hesap` sınıfını oluşturdum, içine özellikleri (property) ve metotları yazdım.
- `Vadeli` ve `Vadesiz` sınıflarını `:` operatörüyle `Hesap` sınıfından kalıtım alarak oluşturdum.
- .NET kurallarına uymak ve kodu düzenli tutmak için her sınıfı ayrı bir dosyaya taşıdım ve modelleri `Models` klasöründe topladım.

### 2. Kullanıcıdan Veri Alma

- `Console.ReadLine()` her zaman `string` döndürür. Sayı ya da tarih gibi başka bir türe ihtiyaç varsa dönüştürmek gerekir:
  ```csharp
  DateTime vadeTarihi = DateTime.Parse(Console.ReadLine());
  ```
- Kullanıcı geçersiz bir değer girerse `Parse` hata fırlatır. Bunun yerine `TryParse` kullanmak daha güvenlidir, çünkü dönüşümün başarılı olup olmadığını `bool` olarak döndürür:
  ```csharp
  if (int.TryParse(Console.ReadLine(), out int deger)) { /* ... */ }
  ```

### 3. Kalıtım, Constructor ve Namespace

- Alt sınıfta `base.Metot()` çağrılırsa üst sınıfın metodu da çalışır ve çıktısı ekranda görünür.
- Bir alt sınıftan nesne oluşturulduğunda önce üst sınıfın constructor'ı çalışır. Constructor içinde kullanıcıdan giriş almak bu yüzden sorun çıkardı: oluşturulan her nesne için giriş işlemi tekrar tekrar çalıştı. Çözüm olarak giriş işlemini constructor'dan çıkarıp ayrı bir metoda taşıdım.
- Bir sınıfı başka bir dosyada kullanmak için `namespace` ve `using` tanımlanır:
  ```csharp
  namespace hesap.vadeli;   // sınıfın bulunduğu dosyada
  using hesap.vadeli;       // sınıfın kullanıldığı dosyada
  ```

### 4. Abstract Sınıf ve Static Metotlar

- `abstract` bir sınıftan doğrudan nesne oluşturulamaz (`new Hesap()` yazılamaz). Ortak davranışlar burada tanımlanır, sınıfa özel davranışlar ise alt sınıflarda `override` edilir. Örneğin `ParaCek` metodu `Hesap` içinde `abstract` olarak tanımlandı, vadeli ve vadesiz hesaplar kendi kurallarıyla bunu uyguluyor.
- `static` üyeler nesneye değil sınıfa aittir: bellekte tek bir kopyası bulunur ve nesne oluşturmadan sınıf adıyla çağrılır. Projede şifre hash'leme ve doğrulama metotları bu şekilde tanımlandı:
  ```csharp
  string hash = Hesap.HashPassword(sifre);
  ```
- Her nesnenin kendi özellik değerleri vardır. İşlemler yanlış nesne üzerinden yapılırsa, örneğin her seferinde yeni bir nesne oluşturulursa, bakiye hep başlangıç değerinden (0) başlıyormuş gibi görünür. Bu yüzden işlemleri giriş yapılan hesabın nesnesi üzerinden yapmak gerekir.

### 5. Hata Yönetimi (try-catch)

- **Standart try-catch:** Hata oluşursa program çökmez, kontrol `catch` bloğuna geçer.
- **Parametreli catch:** `catch (Exception e)` ile hatanın ayrıntılarına ulaşılır. `e.Message` sistemin verdiği hata mesajını içerir.
  ```csharp
  try { /* ... */ }
  catch (Exception e)
  {
      Console.WriteLine($"Hata mesajı: {e.Message}");
  }
  ```
- **Çoklu catch blokları:** Farklı hata türleri ayrı ayrı yakalanabilir. Özel türler önce, genel `Exception` en sona yazılır:
  ```csharp
  try { /* ... */ }
  catch (FormatException)   { Console.WriteLine("Geçersiz format."); }
  catch (OverflowException) { Console.WriteLine("Sayı çok büyük."); }
  catch (Exception e)       { Console.WriteLine(e.Message); }
  ```
- **try-catch-finally:** `finally` bloğu hata oluşsa da oluşmasa da, hatta `try` içinde `return` olsa bile her durumda çalışır. Kaynakları kapatmak gibi işler için kullanılır.
- **when filtresi:** Hatanın yakalanmasını bir koşula bağlar:
  ```csharp
  catch (Exception ex) when (hataKodu == 500)
  {
      Console.WriteLine("Kritik sunucu hatası yakalandı.");
  }
  ```
- **throw:** Programın kendi kurallarına aykırı bir durumu hata olarak bildirmek için kullanılır:
  ```csharp
  if (yas < 18)
      throw new Exception("18 yaşından küçükler kayıt olamaz!");
  ```
- Projede vadeli hesaptan para çekerken kullanıcı geçersiz bir tarih girerse program çökmesin diye `try-catch` kullandım.

### 6. String Birleştirme Yöntemleri

```csharp
string selam1 = "Merhaba " + isim;                       // + operatörü
string selam2 = $"Merhaba {isim}";                       // string interpolation ($)
string selam3 = string.Format("Merhaba {0}", isim);      // Format metodu
string liste  = string.Join(", ", isimler);              // Join: diziyi ayraçla birleştirir

var sb = new StringBuilder();                            // StringBuilder: döngü içinde çok
sb.Append("Merhaba ").Append(isim);                      // sayıda birleştirme yaparken
string selam4 = sb.ToString();                           // daha performanslıdır
```

### 7. Programı Sonlandırma: `Environment.Exit`

- `Environment.Exit(0)` çalışan programı tamamen kapatır.
- Bunu eklemeden önce kullanıcı yanlış hesap numarası veya şifre girse bile program işlemlere devam ediyordu. Hatalı girişte programın sonlanması için `Environment.Exit(0)` kullandım.
- Parantez içindeki sayıya **çıkış kodu** denir ve program kapanırken işletim sistemine durumu bildirir: `0` başarılı kapanış, `0` dışındaki değerler genellikle bir hata anlamına gelir.

### 8. Entity Framework Core ve Veritabanı

- **ORM (Object Relational Mapping):** Veritabanı tablolarını C# sınıflarıyla eşleştirir. Böylece SQL yazmadan C# koduyla veritabanı işlemleri yapılabilir.
- **Entity Framework (EF):** .NET'in ORM aracıdır. Yazılan LINQ sorguları arka planda SQL'e çevrilir.
- **ADO.NET (ActiveX Data Objects):** .NET'te veritabanıyla iletişim kurmak için kullanılan temel teknolojidir. EF bunun üzerine kurulu bir katmandır.
- **Primary key:** Bir tablodaki her kaydı benzersiz olarak tanımlayan alandır. EF Core'da `Id` adlı bir özellik otomatik olarak primary key kabul edilir.
- **DbSet ve abstract sınıf:** Başlangıçta `DbSet<Hesap>` tanımlamayı denedim, ancak `Hesap` soyut bir sınıf olduğundan bu şekilde kullanamadım. Bunun yerine her hesap türü için ayrı bir `DbSet` tanımladım:
  ```csharp
  public DbSet<Vadeli> Vadeliler { get; set; }
  public DbSet<Vadesiz> Vadesizler { get; set; }
  ```
- **Migration:** Model sınıflarındaki değişiklikler migration'larla veritabanına aktarılır. Uygulama her başladığında `db.Database.Migrate()` bekleyen migration'ları uygular.

---

## Geliştirilebilecek Noktalar

- Para tutarları için `double` yerine `decimal` kullanmak
- Vadeli hesabın vade tarihini kullanıcıdan istemek yerine veritabanında saklamak
- Negatif tutar girişlerini ve aynı hesap numarasıyla tekrar kayıt açılmasını engellemek
- Bağlantı cümlesini koddan çıkarıp `appsettings.json` dosyasına taşımak
- Tek işlemden sonra kapanmak yerine birden fazla işleme izin veren bir menü döngüsü eklemek
