namespace dotnet_store.Data;

public class Order
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public DateTime SiparisTarihi { get; set; }
   
   
    public string UserName { get; set; } = null!;

    public string AdSoyad { get; set; } = null!;
    public string CustomerId { get; set; } = null!;

    public string Sehir { get; set; } = null!;
    public string AdresSatiri { get; set; } = null!;

    public string? PostaKodu { get; set; }

    public string Telefon { get; set; } = null!;

    public string SiparisNotu { get; set; } = null!;

    public double ToplamFiyat { get; set; } = 0;

    public List<OrderItem> OrderItems { get; set; } = new();

    // Kart bilgileri
    public string KartNumarasi { get; set; } = null!;
    public string SonKullanmaAy { get; set; } = null!;
    public string SonKullanmaYil { get; set; } = null!;
    public string Cvv { get; set; } = null!;
}


public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
   

    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public double Fiyat { get; set; } = 0;

    public int Miktar { get; set; } = 0;


   
   
}