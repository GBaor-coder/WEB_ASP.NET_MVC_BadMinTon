using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Helpers
{
    public static class SessionHelper
    {
        private const string CartSessionKey = "ShoppingCart";

        // ======================== ADMIN SESSION ========================

        private const string UserIdKey = "AdminUserId";
        private const string UsernameKey = "AdminUsername";
        private const string FullNameKey = "AdminFullName";
        private const string RoleKey = "AdminRole";

        public static void SetAdminSession(int userId, string username, string fullName, string role)
        {
            HttpContext.Current.Session[UserIdKey] = userId;
            HttpContext.Current.Session[UsernameKey] = username;
            HttpContext.Current.Session[FullNameKey] = fullName;
            HttpContext.Current.Session[RoleKey] = role;
        }

        public static int GetUserId()
        {
            if (HttpContext.Current.Session[UserIdKey] != null)
                return (int)HttpContext.Current.Session[UserIdKey];
            return 0;
        }

        public static string GetUsername()
        {
            return HttpContext.Current.Session[UsernameKey]?.ToString() ?? "";
        }

        public static string GetFullName()
        {
            return HttpContext.Current.Session[FullNameKey]?.ToString() ?? "";
        }

        public static string GetRole()
        {
            return HttpContext.Current.Session[RoleKey]?.ToString() ?? "";
        }

        public static void ClearSession()
        {
            HttpContext.Current.Session.Abandon();
        }

        // ======================== CART OPERATIONS ========================

        public static CartViewModel GetCart()
        {
            var session = HttpContext.Current.Session[CartSessionKey];
            if (session == null)
                return new CartViewModel();
            return (CartViewModel)session;
        }

        private static void SaveCart(CartViewModel cart)
        {
            HttpContext.Current.Session[CartSessionKey] = cart;
        }

        public static CartViewModel AddToCart(int productId, string productName, string imageUrl,
            decimal price, decimal? salePrice, int quantity, int stock, string sku)
        {
            var cart = GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                if (existingItem.Quantity > existingItem.Stock)
                    existingItem.Quantity = existingItem.Stock;
            }
            else
            {
                cart.Items.Add(new CartItemViewModel
                {
                    ProductId = productId,
                    ProductName = productName,
                    ImageUrl = imageUrl,
                    Price = price,
                    SalePrice = salePrice,
                    Quantity = quantity,
                    Stock = stock,
                    SKU = sku
                });
            }

            SaveCart(cart);
            return cart;
        }

        public static CartViewModel UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Items.Remove(item);
                }
                else
                {
                    item.Quantity = quantity > item.Stock ? item.Stock : quantity;
                }
                SaveCart(cart);
            }
            return cart;
        }

        public static CartViewModel RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Items.Remove(item);
                SaveCart(cart);
            }
            return cart;
        }

        public static void ClearCart()
        {
            HttpContext.Current.Session.Remove(CartSessionKey);
        }
    }
}
