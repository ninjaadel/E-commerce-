namespace dotnet_store.Data;


public class Card
{
    public int CardId { get; set; }

    public string CustomerId { get; set; } = null!;

    public List<CardItem> CardItems { get; set; } = new();

    public decimal AraToplam()
    {
        return CardItems?.Where(item => item.Product != null)
                        .Sum(item => item.Product.Price * item.Miktar) ?? 0m;
    }

    public decimal Toplam()
    {
        return AraToplam() * 1.18m; // KDV dahil
    }
    public void AddItem(Product product, int quantity)
    {
        var existingItem = CardItems.FirstOrDefault(i => i.ProductId == product.Id);

        if (existingItem == null)
        {
            CardItems.Add(new CardItem
            {
                ProductId = product.Id,
                Product = product,
                Miktar = quantity
            });
        }
        else
        {
            existingItem.Miktar += quantity;
        }
    }

    public decimal VergiTutari()
    {
        return AraToplam() * 0.18m; // Sadece vergi tutarı
    }

}


public class CardItem
{
    public int CardItemId { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int CardId { get; set; }
    public Card Card { get; set; } = null!;
    
    public int Miktar { get; set; }
}