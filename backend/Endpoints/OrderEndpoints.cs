using ImperialGems.Api.Data;
using ImperialGems.Api.Domain;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ImperialGems.Api.Endpoints
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/orders").RequireAuthorization();

            g.MapPost("/checkout", async (
                ClaimsPrincipal user,
                AppDb db) =>
            {
                var userIdClaim = user.FindFirst("uid") ?? user.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Results.Unauthorized();

                if (!int.TryParse(userIdClaim.Value, out var userId))
                    return Results.Unauthorized();

                var cartItems = await db.CartItems
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                if (cartItems.Count == 0)
                    return Results.BadRequest(new { error = "Cart is empty" });

                if (cartItems.Any(ci => ci.Qty < 1))
                {
                    return Results.BadRequest(new
                    {
                        error = "Invalid cart state. Please update your cart before checkout."
                    });
                }

                var productIds = cartItems.Select(ci => ci.ProductId).Distinct().ToList();
                var products = await db.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                foreach (var line in cartItems)
                {
                    if (!products.TryGetValue(line.ProductId, out var p))
                    {
                        return Results.BadRequest(new
                        {
                            error = $"Product {line.ProductId} not found."
                        });
                    }

                    if (line.Qty > p.Stock)
                    {
                        return Results.BadRequest(new
                        {
                            error = $"Insufficient stock '{p.Name}'. Only {p.Stock} left, you requested {line.Qty}"
                        });
                    }
                }

                using var tx = await db.Database.BeginTransactionAsync();
                try
                {
                    var order = new Order
                    {
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow
                    };

                    db.Orders.Add(order);
                    await db.SaveChangesAsync();

                    foreach (var ci in cartItems)
                    {
                        var prod = products[ci.ProductId];

                        var oi = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = ci.ProductId,
                            Quantity = ci.Qty,
                            UnitPrice = prod.Price
                        };

                        db.OrderItems.Add(oi);

                        prod.Stock -= ci.Qty;
                        if (prod.Stock < 0)
                        {
                            await tx.RollbackAsync();
                            return Results.BadRequest(new
                            {
                                error = $"Not enough stock for '{prod.Name}'"
                            });
                        }
                    }

                    db.CartItems.RemoveRange(cartItems);

                    await db.SaveChangesAsync();
                    await tx.CommitAsync();

                    return Results.Ok(new { orderId = order.Id });
                }
                catch
                {
                    await tx.RollbackAsync();
                    return Results.Problem("Failed to place the order");
                }
            })
            .RequireAuthorization();

            g.MapGet("/my", async (ClaimsPrincipal user, AppDb db) =>
            {
                var uid = GetUid(user); if (uid == null) return Results.Unauthorized();

                var orders = await db.Orders.Where(o => o.UserId == uid)
                    .OrderByDescending(o => o.CreatedAt)
                    .Include(o => o.Items)
                    .ToListAsync();

                var result = orders.Select(o => new
                {
                    o.Id,
                    o.CreatedAt,
                    Items = o.Items.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice, Subtotal = i.UnitPrice * i.Quantity }),
                    Total = o.Items.Sum(i => i.UnitPrice * i.Quantity)
                });

                return Results.Ok(result);
            });

            return app;
        }

        static int? GetUid(ClaimsPrincipal user)
        {
            var claim = user.Claims.FirstOrDefault(c => c.Type == "uid" || c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            if (claim == null) return null;
            return int.TryParse(claim.Value, out var id) ? id : null;
        }
    }
}