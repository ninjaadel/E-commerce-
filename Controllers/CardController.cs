using System;
using System.Threading.Tasks;
using dotnet_store.Data;
using dotnet_store.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;


public class CardController : Controller
    {

        private readonly ICardService _cardService;

        public CardController(ICardService cardService)
        {
            _cardService = cardService;

        }

    public async Task<ActionResult> Index()
    {
        var customerId = User.Identity?.Name ?? Request.Cookies["CustomerId"];
        customerId = await _cardService.EnsureCustomerIdAsync(customerId, Response.Cookies);

        var card = await _cardService.GetOrCreateCardAsync(customerId);
        
        return View(card);
    }

    public async Task<ActionResult> AddCard(int cardItemId, int miktar = 1)
    {
        try
        {
            var customerId = User.Identity?.Name ?? Request.Cookies["CustomerId"];
            customerId = await _cardService.EnsureCustomerIdAsync(customerId, Response.Cookies);

            var card = await _cardService.AddToCardAsync(cardItemId, miktar, customerId);
            
            if (card == null)
            {
                TempData["hata"] = "Ürün bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            TempData["mesaj"] = "Ürün sepete eklendi.";
            return RedirectToAction("Index", "Card");
        }
        catch (Exception)
        {
            TempData["hata"] = "Sepete eklenirken bir hata oluştu.";
            return RedirectToAction("Index", "Card");
        }
    }

        [HttpPost]
        public async Task<ActionResult> RemoveItem(int cardItemId)
        {
            try
            {
                var customerId = User.Identity?.Name ?? Request.Cookies["CustomerId"];
                
                if (string.IsNullOrEmpty(customerId))
                {
                    TempData["hata"] = "Sepet bulunamadı.";
                    return RedirectToAction("Index");
                }

                var success = await _cardService.RemoveFromCardAsync(cardItemId, customerId);
                
                if (success)
                {
                    TempData["mesaj"] = "Ürün sepetten çıkarıldı.";
                }
                else
                {
                    TempData["hata"] = "Ürün sepette bulunamadı.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["hata"] = "Ürün silinirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

    }
