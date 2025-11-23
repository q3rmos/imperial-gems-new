namespace ImperialGems.Api.Dtos
{
    public record RegisterRequest(string Login, string Password);
    public record LoginRequest(string Login, string Password);

    public record ProductDto(
        int Id, string Sku, string Name, string Category,
        string Metal, string Color, string Gemstone, string GemCut,
        decimal GemCarat, string Size, decimal WeightGr,
        decimal Price, int Stock, string MainImageUrl);

    public record ProductFilter(
        string? Category, string? Metal, string? Gemstone,
        decimal? Min, decimal? Max, string? Q, string? Sort,
        int Page = 1, int PageSize = 20);

    public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

    public record AddToCartRequest
    {
        public int ProductId { get; set; }
        public int Qty { get; set; }
    }
    public record CartLineDto(int ProductId, string Name, string Sku, decimal Price, int Qty, decimal Subtotal);
    public record CartDto(List<CartLineDto> Items, decimal Total);
}