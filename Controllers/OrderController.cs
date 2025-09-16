using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using dotnet_store.Models.Order;
using dotnet_store.Services;
using dotnet_store.Data;
using Microsoft.AspNetCore.Authorization;
using Iyzipay.Model;
using Iyzipay;
using Iyzipay.Request;

namespace dotnet_store.Controllers;


public class OrderController : Controller
{
    private readonly ICardService _cardService;

    private readonly DataContext _context;

    private readonly IConfiguration _configuration;

    public OrderController(ICardService cardService, DataContext context, IConfiguration configuration)
    {
        _cardService = cardService;
        _context = context;
        _configuration = configuration;
    }


    [Authorize(Roles = "Admin")]
    public ActionResult Index()
    {
        return View(_context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToList());
    }


    [Authorize(Roles = "Admin")]
    public ActionResult Details(int id)
    {
        return View();
    }



    public async Task<ActionResult> CheckOut()
    {
        var customerId = User.Identity?.Name ?? Request.Cookies["CustomerId"];
        customerId = await _cardService.EnsureCustomerIdAsync(customerId, Response.Cookies);
        var userCard = await _cardService.GetOrCreateCardAsync(customerId);

        ViewBag.Card = userCard;
        return View(new OrderCreateModel());
    }


    [HttpPost]
    public async Task<ActionResult> CheckOut(OrderCreateModel model)
    {
        // Kullanıcı veya misafir ID'sini al
        var customerId = User.Identity?.Name ?? Request.Cookies["CustomerId"];

        // Sepeti manuel olarak bul
        var userCard = await _context.Cards
            .Include(c => c.CardItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (userCard == null || userCard.CardItems == null || userCard.CardItems.Count == 0)
        {
            ModelState.AddModelError("", "Sepetiniz boş!");
            ViewBag.Card = userCard;
            return View(model);
        }

        // ModelState kontrolü kaldırıldı

        // Siparişi oluştur
        var order = new dotnet_store.Data.Order
        {
            AdSoyad = model.AdSoyad ?? "",
            Sehir = model.Sehir ?? "",
            AdresSatiri = model.AdresSatiri ?? "",
            PostaKodu = model.PostaKodu ?? "",
            Telefon = model.Telefon ?? "",

            SiparisNotu = model.SiparisNotu ?? "",
            SiparisTarihi = DateTime.Now,
            ToplamFiyat = userCard.CardItems.Sum(ci => (double)ci.Product.Price * ci.Miktar),
            CustomerId = customerId ?? "",
            UserName = User.Identity?.Name ?? "Anonim",
            OrderItems = new List<dotnet_store.Data.OrderItem>()
        };

        var payment = await ProccessPayment();

        if (payment.Status == "success")
        {
            // Sepetteki ürünleri siparişe ekle
            foreach (var ci in userCard.CardItems)
            {
                var orderItem = new dotnet_store.Data.OrderItem
                {
                    ProductId = ci.ProductId,
                    Product = ci.Product,
                    Fiyat = (double)ci.Product.Price,
                    Miktar = ci.Miktar
                };
                order.OrderItems.Add(orderItem);
            }

            // Siparişi veritabanına ekle
            _context.Orders.Add(order);

            // Sepeti ve ürünlerini sil
            _context.CardItems.RemoveRange(userCard.CardItems);
            _context.Cards.Remove(userCard);

            await _context.SaveChangesAsync();

            // Sipariş tamamlandı sayfasına yönlendir
            return RedirectToAction("OrderCompleted", new { id = order.Id });
        }
        else
        {
            ModelState.AddModelError("", "Ödeme işlemi başarısız: " + payment.ErrorMessage);
            ViewBag.Card = userCard;
            return View(model);
        }
    }


    public async Task<ActionResult> OrderCompleted(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return View(order);
    }

    public ActionResult OrderList()
    {

        var UserName = User.Identity?.Name;
        var orders = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.UserName == UserName)
            .ToList();
        return View(orders);
    }
    
    private async Task<Payment> ProccessPayment()
    {
        Options options = new Options();
options.ApiKey = _configuration["Payment:ApiKey"];
options.SecretKey = _configuration["Payment:SecretKey"];
options.BaseUrl = "https://sandbox-api.iyzipay.com";
		
CreatePaymentRequest request = new CreatePaymentRequest();
request.Locale = Locale.TR.ToString();
request.ConversationId = "123456789";
request.Price = "1";
request.PaidPrice = "1.2";
request.Currency = Currency.TRY.ToString();
request.Installment = 1;
request.BasketId = "B67832";
request.PaymentChannel = PaymentChannel.WEB.ToString();
request.PaymentGroup = PaymentGroup.PRODUCT.ToString();

PaymentCard paymentCard = new PaymentCard();
paymentCard.CardHolderName = "John Doe";
paymentCard.CardNumber = "5528790000000008";
paymentCard.ExpireMonth = "12";
paymentCard.ExpireYear = "2030";
paymentCard.Cvc = "123";
paymentCard.RegisterCard = 0;
request.PaymentCard = paymentCard;

Buyer buyer = new Buyer();
buyer.Id = "BY789";
buyer.Name = "John";
buyer.Surname = "Doe";
buyer.GsmNumber = "+905350000000";
buyer.Email = "email@email.com";
buyer.IdentityNumber = "74300864791";
buyer.LastLoginDate = "2015-10-05 12:43:35";
buyer.RegistrationDate = "2013-04-21 15:12:09";
buyer.RegistrationAddress = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
buyer.Ip = "85.34.78.112";
buyer.City = "Istanbul";
buyer.Country = "Turkey";
buyer.ZipCode = "34732";
request.Buyer = buyer;

Address shippingAddress = new Address();
shippingAddress.ContactName = "Jane Doe";
shippingAddress.City = "Istanbul";
shippingAddress.Country = "Turkey";
shippingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
shippingAddress.ZipCode = "34742";
request.ShippingAddress = shippingAddress;

Address billingAddress = new Address();
billingAddress.ContactName = "Jane Doe";
billingAddress.City = "Istanbul";
billingAddress.Country = "Turkey";
billingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
billingAddress.ZipCode = "34742";
request.BillingAddress = billingAddress;

List<BasketItem> basketItems = new List<BasketItem>();
BasketItem firstBasketItem = new BasketItem();
firstBasketItem.Id = "BI101";
firstBasketItem.Name = "Binocular";
firstBasketItem.Category1 = "Collectibles";
firstBasketItem.Category2 = "Accessories";
firstBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
firstBasketItem.Price = "0.3";
basketItems.Add(firstBasketItem);

BasketItem secondBasketItem = new BasketItem();
secondBasketItem.Id = "BI102";
secondBasketItem.Name = "Game code";
secondBasketItem.Category1 = "Game";
secondBasketItem.Category2 = "Online Game Items";
secondBasketItem.ItemType = BasketItemType.VIRTUAL.ToString();
secondBasketItem.Price = "0.5";
basketItems.Add(secondBasketItem);

BasketItem thirdBasketItem = new BasketItem();
thirdBasketItem.Id = "BI103";
thirdBasketItem.Name = "Usb";
thirdBasketItem.Category1 = "Electronics";
thirdBasketItem.Category2 = "Usb / Cable";
thirdBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
thirdBasketItem.Price = "0.2";
basketItems.Add(thirdBasketItem);
request.BasketItems = basketItems;


        return await Payment.Create(request, options);
    }
}
