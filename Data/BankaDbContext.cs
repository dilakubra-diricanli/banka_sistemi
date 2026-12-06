using System;
using hesap.vadeli;
using hesap.vadesiz;
using Microsoft.EntityFrameworkCore;

public class BankaDbContext : DbContext
{
    
    public DbSet<Vadeli> Vadeliler{get; set;}
    public DbSet<Vadesiz> Vadesizler{get; set;}
  

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.\\SQLSERVER_2025;Database=BankaSistemiDb;Trusted_Connection=True;TrustServerCertificate=True");

    }
}

