using ImperialGems.Api.Data;
using ImperialGems.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ImperialGems.Api.Endpoints
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/products");

            g.MapGet("/", async (AppDb db, string? cat, string? metal, string? gem, decimal? min, decimal? max, string? q, string? sort, int page = 1, int pageSize = 20) =>
            {
                var query = db.Products.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(cat)) query = query.Where(p => p.Category == cat);
                if (!string.IsNullOrWhiteSpace(metal)) query = query.Where(p => p.Metal == metal);
                if (!string.IsNullOrWhiteSpace(gem)) query = query.Where(p => p.Gemstone == gem);
                if (min.HasValue) query = query.Where(p => p.Price >= min.Value);
                if (max.HasValue) query = query.Where(p => p.Price <= max.Value);
                if (!string.IsNullOrWhiteSpace(q))
                {
                    q = q.Trim();
                    query = query.Where(p =>
                        p.Name.Contains(q) || p.Sku.Contains(q) ||
                        p.Gemstone.Contains(q) || p.Metal.Contains(q));
                }

                query = sort switch
                {
                    "price" => query.OrderBy(p => p.Price),
                    "-price" => query.OrderByDescending(p => p.Price),
                    "created" => query.OrderBy(p => p.CreatedAt),
                    "-created" => query.OrderByDescending(p => p.CreatedAt),
                    _ => query.OrderBy(p => p.Id)
                };

                var total = await query.CountAsync();
                page = Math.Max(1, page);
                pageSize = Math.Clamp(pageSize, 1, 100);

                var skip = (page - 1) * pageSize;

                if (skip > total) skip = total;
                if (skip < 0) skip = 0;

                var items = await query.Skip(skip).Take(pageSize)
                    .Select(p => new ProductDto(
                        p.Id, p.Sku, p.Name, p.Category, p.Metal, p.Color, p.Gemstone, p.GemCut,
                        p.GemCarat, p.Size, p.WeightGr, p.Price, p.Stock, p.MainImageUrl))
                    .ToListAsync();

                return Results.Ok(new PagedResult<ProductDto>(items, total, page, pageSize));
            });

            g.MapGet("/{id:int}", async (int id, AppDb db) =>
            {
                var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (p is null) return Results.NotFound();

                return Results.Ok(new ProductDto(
                    p.Id, p.Sku, p.Name, p.Category, p.Metal, p.Color, p.Gemstone, p.GemCut,
                    p.GemCarat, p.Size, p.WeightGr, p.Price, p.Stock, p.MainImageUrl));
            });

            g.MapPost("/", async (ImperialGems.Api.Validation.CreateProductRequest req, AppDb db) =>
            {
                var exists = await db.Products.AnyAsync(p => p.Sku == req.Sku);
                if (exists) return Results.Conflict(new { error = "SKU already exists" });

                var p = new Domain.Product
                {
                    Sku = req.Sku,
                    Name = req.Name,
                    Category = req.Category,
                    Metal = req.Metal,
                    Color = req.Color,
                    Gemstone = req.Gemstone,
                    GemCut = req.GemCut,
                    GemCarat = req.GemCarat,
                    Size = req.Size,
                    WeightGr = req.WeightGr,
                    Price = req.Price,
                    Stock = req.Stock,
                    MainImageUrl = req.MainImageUrl,
                    CreatedAt = DateTime.UtcNow
                };
                db.Products.Add(p);
                await db.SaveChangesAsync();
                return Results.Created($"/api/products/{p.Id}", new { id = p.Id });
            }).RequireAuthorization(p => p.RequireRole("admin"));

            g.MapPut("/{id:int}", async (int id, ImperialGems.Api.Validation.CreateProductRequest req, AppDb db) =>
            {
                var p = await db.Products.FindAsync(id);
                if (p is null) return Results.NotFound();
                p.Sku = req.Sku; p.Name = req.Name; p.Category = req.Category; p.Metal = req.Metal;
                p.Color = req.Color; p.Gemstone = req.Gemstone; p.GemCut = req.GemCut;
                p.GemCarat = req.GemCarat; p.Size = req.Size; p.WeightGr = req.WeightGr;
                p.Price = req.Price; p.Stock = req.Stock; p.MainImageUrl = req.MainImageUrl;
                p.UpdatedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("admin"));

            g.MapDelete("/{id:int}", async (int id, AppDb db) =>
            {
                var p = await db.Products.FindAsync(id);
                if (p is null) return Results.NotFound();
                db.Products.Remove(p);
                await db.SaveChangesAsync();
                return Results.NoContent();
            }).RequireAuthorization(p => p.RequireRole("admin"));


            return app;
        }
    }
}