using System;
using System.Collections.Generic;
using System.Linq;
using Ecommerce.Core.Models;
using Ecommerce.Core.ViewModels;

namespace Ecommerce.Web.Infrastructure.Asmx
{
    // Bearer token envelope returned by AuthService.asmx/Login and /Register.
    // Local twin of the backend's AuthTokenResponse; ExpiresAtUtc arrives as a
    // /Date(ms)/ string which JSON.NET parses into DateTime natively.
    public class AsmxAuthToken
    {
        public DateTime ExpiresAtUtc { get; set; }
        public string AccessToken { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
    }

    // Shipping option from CheckoutService.asmx/GetShippingOptions.
    public class AsmxShippingOption
    {
        public string Name { get; set; }
        public decimal Cost { get; set; }
    }

    // Typed wrappers for the ASMX endpoints. Each wrapper posts the body the
    // service expects and deserializes the "d" payload straight back into the
    // Core view models this project already uses, so the data-binding code in
    // pages/controls does not change.
    public static class AsmxApi
    {
        // All four GetList body keys are required by the service (null ok).
        public static ProductListViewModel GetProducts(ProductFilterViewModel filter)
        {
            return AsmxClient.Post<ProductListViewModel>("ProductsService.asmx/GetList", new
            {
                categoryId = filter.CategoryId,
                minPrice = filter.MinPrice,
                maxPrice = filter.MaxPrice,
                sortBy = filter.SortBy
            });
        }

        // Unknown id returns {"d":null}, which the client maps to null.
        public static ProductDetailViewModel GetProductDetail(int id)
        {
            return AsmxClient.Post<ProductDetailViewModel>("ProductsService.asmx/GetDetail", new { id });
        }

        public static List<CategoryNode> GetCategoryTree()
        {
            return AsmxClient.Post<List<CategoryNode>>("CategoriesService.asmx/GetTree", new { });
        }

        // Server-authoritative cart pricing (CartService.asmx/Price): only
        // ProductId + Quantity are sent; names, prices, and totals come back
        // from the backend catalog. Unknown/inactive products are dropped,
        // quantities < 1 are clamped to 1.
        public static Cart PriceCart(Cart cart)
        {
            var lines = cart.Items
                .Select(i => new { ProductId = i.ProductId, Quantity = i.Quantity })
                .ToList();
            return AsmxClient.Post<Cart>("CartService.asmx/Price", new { lines });
        }

        // AuthService.asmx/Login -> token envelope. Throws AsmxException(400)
        // on bad credentials, AsmxUnavailableException when the backend is down.
        public static AsmxAuthToken Login(string email, string password, bool rememberMe)
        {
            return AsmxClient.Post<AsmxAuthToken>("AuthService.asmx/Login", new
            {
                email,
                password,
                rememberMe
            });
        }

        // AuthService.asmx/Register -> token envelope for the new account.
        public static AsmxAuthToken Register(string email, string fullName, string password, string confirmPassword)
        {
            return AsmxClient.Post<AsmxAuthToken>("AuthService.asmx/Register", new
            {
                email,
                fullName,
                password,
                confirmPassword
            });
        }

        public static List<AsmxShippingOption> GetShippingOptions()
        {
            return AsmxClient.Post<List<AsmxShippingOption>>("CheckoutService.asmx/GetShippingOptions", new { });
        }

        // CheckoutService.asmx/PlaceOrder (bearer). The backend re-prices the
        // cart, re-validates address/payment/shipping, and persists the order;
        // the returned { OrderId, Total } is authoritative.
        public static ConfirmationViewModel PlaceOrder(string bearerToken, CheckoutInfo info, Cart cart, PaymentViewModel payment)
        {
            var request = new
            {
                Lines = cart.Items
                    .Select(i => new { ProductId = i.ProductId, Quantity = i.Quantity })
                    .ToList(),
                Address = new
                {
                    FullName = info.Address.FullName,
                    Email = info.Address.Email,
                    AddressLine = info.Address.AddressLine,
                    City = info.Address.City,
                    PostalCode = info.Address.PostalCode,
                    Country = info.Address.Country
                },
                ShippingMethod = info.ShippingMethod,
                Payment = new
                {
                    CardName = payment.CardName,
                    CardNumber = payment.CardNumber,
                    Expiry = payment.Expiry,
                    Cvv = payment.Cvv
                }
            };
            return AsmxClient.Post<ConfirmationViewModel>("CheckoutService.asmx/PlaceOrder", new { request }, bearerToken);
        }

        // OrdersService.asmx/GetHistory (bearer). CreatedUtc arrives as
        // /Date(ms)/ and parses into DateTime natively.
        public static List<OrderSummary> GetOrderHistory(string bearerToken)
        {
            return AsmxClient.Post<List<OrderSummary>>("OrdersService.asmx/GetHistory", new { }, bearerToken);
        }
    }
}
