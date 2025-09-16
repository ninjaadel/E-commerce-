using System;
using System.Collections.Generic;

namespace dotnet_store.Models.Order
{
    public class Order
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string Sehir { get; set; } = null!;
        public string AdresSatiri { get; set; } = null!;
        public string PostaKodu { get; set; } = null!;
        public string Telefon { get; set; } = null!;
        public string SiparisNotu { get; set; } = null!;
  
        public DateTime SiparisTarihi { get; set; }
        public double ToplamFiyat { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public double Fiyat { get; set; }
        public int Miktar { get; set; }
    }
}
