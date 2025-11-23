using ImperialGems.Api.Data;
using ImperialGems.Api.Domain;
using ImperialGems.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ImperialGems.Api.Endpoints
{
    public static class CartEndpoints
    {
        public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/cart").RequireAuthorization();

            g.MapPost("/add", async (
                AddToCartRequest req,
                ClaimsPrincipal user,
                AppDb db) =>
            {
                var userIdClaim = user.FindFirst("uid") ?? user.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Results.Unauthorized();

                if (!int.TryParse(userIdClaim.Value, out var userId))
                    return Results.Unauthorized();

                if (req.Qty <= 0)
                    return Results.BadRequest(new { error = "Quantity must be >= 1" });

                var addQty = req.Qty > 100 ? 100 : req.Qty;

                var product = await db.Products.FindAsync(req.ProductId);
                if (product == null)
                    return Results.NotFound(new { error = "Product not found" });

                var item = await db.CartItems
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == req.ProductId);

                if (item == null)
                {
                    item = new CartItem
                    {
                        UserId = userId,
                        ProductId = req.ProductId,
                        Qty = addQty
                    };
                    if (item.Qty < 1)
                        item.Qty = 1;

                    db.CartItems.Add(item);
                }
                else
                {
                    item.Qty += addQty;

                    if (item.Qty < 1)
                        item.Qty = 1;

                    if (item.Qty > 1000)
                        item.Qty = 1000;
                }

                await db.SaveChangesAsync();
                return Results.Ok(new { message = "Added" });
            })
            .RequireAuthorization();

            g.MapGet("/", async (ClaimsPrincipal user, AppDb db) =>
            {
                var uid = GetUid(user);
                if (uid == null)
                    return Results.Unauthorized();

                var rawItems = await db.CartItems
                    .Where(c => c.UserId == uid)
                    .ToListAsync();

                var cleanItems = rawItems
                    .Where(ci => ci.Qty > 0)
                    .ToList();

                var productIds = cleanItems.Select(ci => ci.ProductId).Distinct().ToList();

                var products = await db.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                var lines = new List<CartLineDto>();

                foreach (var ci in cleanItems)
                {
                    if (!products.TryGetValue(ci.ProductId, out var p))
                        continue;

                    var subtotal = p.Price * ci.Qty;
                    lines.Add(new CartLineDto(
                        p.Id,
                        p.Name,
                        p.Sku,
                        p.Price,
                        ci.Qty,
                        subtotal
                    ));
                }

                var total = lines.Sum(l => l.Subtotal);

                return Results.Ok(new CartDto(lines, total));
            })
            .RequireAuthorization();

            g.MapDelete("/{productId:int}", async (int productId, ClaimsPrincipal user, AppDb db) =>
            {
                var uid = GetUid(user); if (uid == null) return Results.Unauthorized();

                var item = await db.CartItems.FirstOrDefaultAsync(c => c.UserId == uid && c.ProductId == productId);
                if (item is null) return Results.NotFound();

                db.CartItems.Remove(item);
                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            return app;
        }

        static int? GetUid(ClaimsPrincipal user)
        {
            var claim = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "uid");
            if (claim == null) return null;
            return int.TryParse(claim.Value, out var id) ? id : null;
        }
    }
}