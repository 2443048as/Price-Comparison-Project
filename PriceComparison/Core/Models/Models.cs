namespace PriceComparison.Core.Models
{
    public class User
    {
        public int    Id       { get; set; }
        public string Username { get; set; } = "";
        public string Email    { get; set; } = "";
        public string Password { get; set; } = "";
        public bool   IsAdmin  { get; set; }
    }

    public class Store
    {
        public int    Id      { get; set; }
        public string Name    { get; set; } = "";
        public string Website { get; set; } = "";
    }

    public class Product
    {
        public int    Id          { get; set; }
        public string Name        { get; set; } = "";
        public string Category    { get; set; } = "";
        public string Description { get; set; } = "";
        public string Brand       { get; set; } = "";
        public string ImageEmoji  { get; set; } = "📦";
    }

    public class ProductPriceView
    {
        public int     ProductId    { get; set; }
        public int     PriceId      { get; set; }
        public string  ProductName  { get; set; } = "";
        public string  Category     { get; set; } = "";
        public string  Brand        { get; set; } = "";
        public string  Description  { get; set; } = "";
        public string  ImageEmoji   { get; set; } = "📦";
        public string  StoreName    { get; set; } = "";
        public decimal Price        { get; set; }
        public decimal OriginalPrice { get; set; }
        public double  Rating       { get; set; }
        public int     ReviewCount  { get; set; }
        public string  ProductUrl   { get; set; } = "";
        public bool    InStock      { get; set; } = true;
        public string  Note         { get; set; } = "";
        public string  LabelName    { get; set; } = "";
        public string  ReminderDate { get; set; } = "";
        public string  ReminderTime { get; set; } = "";

        public string PriceDisplay    => $"₹{Price:N0}";
        public string OriginalDisplay => OriginalPrice > Price ? $"₹{OriginalPrice:N0}" : "";
        public int    DiscountPct     => OriginalPrice > Price ? (int)((1 - Price/OriginalPrice)*100) : 0;
        public string RatingDisplay   => $"⭐ {Rating:F1} ({ReviewCount:N0})";
        public string StockDisplay    => InStock ? "✓ In Stock" : "✗ Out of Stock";
    }

    public class FavoriteItem
    {
        public int    UserId      { get; set; }
        public int    ProductId   { get; set; }
        public string Note        { get; set; } = "";
        public string LabelName   { get; set; } = "";
        public string ReminderDate { get; set; } = "";
        public string ReminderTime { get; set; } = "";
    }
}
