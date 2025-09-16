namespace dotnet_store.Models.Order;



public class OrderCreateModel
{  

    public string? AdSoyad { get; set; } 
    public string CustomerId { get; set; } = null!;

    public string? Sehir { get; set; } 
    public string? AdresSatiri { get; set; } 

    public string? PostaKodu { get; set; } 

    public string? Telefon { get; set; } 

    public string? Email { get; set; } // Eğer sipariş için email gerekiyorsa

    public string? SiparisNotu { get; set; } = null!;

    // Kart bilgileri
    public string KartNumarasi { get; set; } = null!;
    public string SonKullanmaAy { get; set; } = null!;
    public string SonKullanmaYil { get; set; } = null!;
    public string Cvv { get; set; } = null!;


}