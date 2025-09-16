using System;
using System.Threading.Tasks;
using dotnet_store.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace dotnet_store.Services
{
    public interface ICardService
    {
        Task<Card?> GetOrCreateCardAsync(string customerId);
        Task<Card?> AddToCardAsync(int productId, int quantity, string customerId);
        Task<bool> RemoveFromCardAsync(int cardItemId, string customerId);
        Task<string> EnsureCustomerIdAsync(string? customerId, IResponseCookies cookies);
        Task MergeGuestCardToUserAsync(string guestCustomerId, string userCustomerId);
    }

    public class CardService : ICardService
    {
        private readonly DataContext _dataContext;

        public CardService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<Card?> GetOrCreateCardAsync(string customerId)
        {
            var card = await _dataContext.Cards
                .Include(c => c.CardItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (card == null)
            {
                card = new Card
                {
                    CustomerId = customerId
                };
                _dataContext.Cards.Add(card);
                await _dataContext.SaveChangesAsync();
            }

            return card;
        }

        public async Task<Card?> AddToCardAsync(int productId, int quantity, string customerId)
        {
            // Ürünün var olup olmadığını kontrol et
            var product = await _dataContext.Products.FindAsync(productId);
            if (product == null)
            {
                return null;
            }

            var card = await _dataContext.Cards
                .Include(c => c.CardItems)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (card == null)
            {
                card = new Card { CustomerId = customerId };
                _dataContext.Cards.Add(card);
            }

            // Card modelindeki AddItem metodunu kullan
            card.AddItem(product, quantity);

            await _dataContext.SaveChangesAsync();
            return card;
        }

        public async Task<bool> RemoveFromCardAsync(int cardItemId, string customerId)
        {
            var cardItem = await _dataContext.CardItems
                .Include(ci => ci.Product)
                .Include(ci => ci.Card)
                .FirstOrDefaultAsync(ci => ci.CardItemId == cardItemId && ci.Card.CustomerId == customerId);

            if (cardItem == null)
            {
                return false;
            }

            _dataContext.CardItems.Remove(cardItem);
            await _dataContext.SaveChangesAsync();
            return true;
        }

        public Task<string> EnsureCustomerIdAsync(string? customerId, IResponseCookies cookies)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                customerId = Guid.NewGuid().ToString();
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(7),
                    IsEssential = true
                };
                cookies.Append("CustomerId", customerId, cookieOptions);
            }

            return Task.FromResult(customerId);
        }

        public async Task MergeGuestCardToUserAsync(string guestCustomerId, string userCustomerId)
        {
            // Misafir sepetini al
            var guestCard = await _dataContext.Cards
                .Include(c => c.CardItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == guestCustomerId);

            if (guestCard?.CardItems?.Any() != true)
            {
                return; // Misafir sepeti boş veya yok
            }

            // Kullanıcı sepetini al veya oluştur
            var userCard = await _dataContext.Cards
                .Include(c => c.CardItems)
                .FirstOrDefaultAsync(c => c.CustomerId == userCustomerId);

            if (userCard == null)
            {
                userCard = new Card { CustomerId = userCustomerId };
                _dataContext.Cards.Add(userCard);
            }

            // Misafir sepetindeki ürünleri kullanıcı sepetine ekle
            foreach (var guestItem in guestCard.CardItems)
            {
                userCard.AddItem(guestItem.Product, guestItem.Miktar);
            }

            // Misafir sepetini sil
            _dataContext.Cards.Remove(guestCard);

            await _dataContext.SaveChangesAsync();
        }
    }
}