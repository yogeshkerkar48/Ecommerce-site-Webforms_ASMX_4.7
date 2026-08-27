using System.Linq;
using Ecommerce.Core.Models;

namespace Ecommerce.Web.Infrastructure.Asmx
{
    // Cart policy for the ASMX migration (Phase 2). The session stays the
    // source of truth for WHICH lines and quantities the user owns (the same
    // client-owned-cart model the Vue app follows with Pinia); every display
    // re-prices through CartService.asmx/Price so names/prices/totals are
    // always server-authoritative. No local fallback: if the backend is
    // unreachable the call fails (by design — the backend is a hard dependency).
    public static class AsmxCart
    {
        // Add/merge a line, validating the product exists on the backend.
        // Mirrors the old local CartService.AddItem semantics: quantity clamps
        // to 1, an existing line merges, an unknown product is a no-op.
        public static Cart AddItem(Cart cart, int productId, int quantity)
        {
            if (quantity < 1) quantity = 1;

            var detail = AsmxApi.GetProductDetail(productId);
            if (detail == null || detail.Product == null)
            {
                return cart; // unknown product (server says so) -> no-op
            }

            var line = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (line != null)
            {
                line.Quantity += quantity;
                return cart;
            }

            cart.Items.Add(new CartLine
            {
                ProductId = productId,
                Name = detail.Product.Name,
                Price = detail.Product.Price,
                Quantity = quantity
            });
            return cart;
        }
    }
}
