using System.Text.Json;

namespace FoodConnect.UI.Services;

public interface ICartService
{
    void AddToCart(int dishId, string dishName, decimal price, decimal? discountPercentage, string? imagePath, int restaurantId, string restaurantName, string? promoCode, decimal? promoDiscountPercentage);
    void RemoveFromCart(int dishId);
    void UpdateQuantity(int dishId, int quantity);
    void ClearCart();
    List<CartItem> GetCartItems();
    decimal GetTotalAmount();
    int GetTotalItems();
    int? GetRestaurantId();
    string? GetRestaurantName();
}

public class CartItem
{
    public int DishId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public string? ImagePath { get; set; }
    public int Quantity { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string? PromoCode { get; set; }
    public decimal? PromoDiscountPercentage { get; set; }
    
    public decimal GetDiscountedPrice()
    {
        if (DiscountPercentage.HasValue && DiscountPercentage.Value > 0)
        {
            return Price * (1 - DiscountPercentage.Value / 100);
        }
        return Price;
    }
    
    public decimal GetItemTotal()
    {
        return GetDiscountedPrice() * Quantity;
    }
}

public class CartService : ICartService
{
    private List<CartItem> _cartItems = new();
    private const string CartStorageKey = "foodconnect_cart";

    public CartService()
    {
        LoadCart();
    }

    public void AddToCart(int dishId, string dishName, decimal price, decimal? discountPercentage, string? imagePath, int restaurantId, string restaurantName, string? promoCode, decimal? promoDiscountPercentage)
    {
        // Check if cart already has items from a different restaurant
        if (_cartItems.Any() && _cartItems[0].RestaurantId != restaurantId)
        {
            throw new InvalidOperationException($"Your cart contains items from {_cartItems[0].RestaurantName}. Please clear your cart or complete that order first.");
        }

        var existingItem = _cartItems.FirstOrDefault(x => x.DishId == dishId);
        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                DishId = dishId,
                DishName = dishName,
                Price = price,
                DiscountPercentage = discountPercentage,
                ImagePath = imagePath,
                Quantity = 1,
                RestaurantId = restaurantId,
                RestaurantName = restaurantName,
                PromoCode = string.IsNullOrWhiteSpace(promoCode) ? null : promoCode.Trim().ToUpper(),
                PromoDiscountPercentage = promoDiscountPercentage
            });
        }
        SaveCart();
    }

    public void RemoveFromCart(int dishId)
    {
        _cartItems.RemoveAll(x => x.DishId == dishId);
        SaveCart();
    }

    public void UpdateQuantity(int dishId, int quantity)
    {
        if (quantity <= 0)
        {
            RemoveFromCart(dishId);
            return;
        }

        var item = _cartItems.FirstOrDefault(x => x.DishId == dishId);
        if (item != null)
        {
            item.Quantity = quantity;
            SaveCart();
        }
    }

    public void ClearCart()
    {
        _cartItems.Clear();
        SaveCart();
    }

    public List<CartItem> GetCartItems()
    {
        return _cartItems.ToList();
    }

    public decimal GetTotalAmount()
    {
        return _cartItems.Sum(x => x.GetItemTotal());
    }

    public int GetTotalItems()
    {
        return _cartItems.Sum(x => x.Quantity);
    }

    public int? GetRestaurantId()
    {
        return _cartItems.FirstOrDefault()?.RestaurantId;
    }

    public string? GetRestaurantName()
    {
        return _cartItems.FirstOrDefault()?.RestaurantName;
    }

    private void SaveCart()
    {
        try
        {
            var json = JsonSerializer.Serialize(_cartItems);
            // In Blazor WebAssembly, we can use JSInterop to store in localStorage
            // For now, we'll keep it in memory. You can enhance this with JSInterop if needed.
        }
        catch { }
    }

    private void LoadCart()
    {
        try
        {
            // Load from localStorage if using JSInterop
            // For now, cart is in-memory only (cleared on page refresh)
            _cartItems = new List<CartItem>();
        }
        catch { }
    }
}

