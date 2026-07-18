using PriceComparison.Core.Models;

namespace PriceComparison.Core.Services
{
    public class AuthService
    {
        public User? CurrentUser { get; private set; }
        public bool  IsLoggedIn  => CurrentUser != null;
        public bool  IsAdmin     => CurrentUser?.IsAdmin == true;

        public string? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) return "Username is required.";
            if (string.IsNullOrWhiteSpace(password))  return "Password is required.";
            var user = DatabaseService.FindUser(username);
            if (user == null || user.Password != password) return "Invalid username or password.";
            CurrentUser = user;
            return null;
        }

        public string? Register(string username, string email, string password, string confirm)
        {
            username = username?.Trim() ?? "";
            email    = email?.Trim()    ?? "";
            if (string.IsNullOrWhiteSpace(username)) return "Username is required.";
            if (username.Length < 3) return "Username must be at least 3 characters.";
            if (string.IsNullOrWhiteSpace(email)) return "Email is required.";
            if (!email.Contains('@')) return "Enter a valid email address.";
            if (string.IsNullOrWhiteSpace(password)) return "Password is required.";
            if (password.Length < 6) return "Password must be at least 6 characters.";
            if (password != confirm) return "Passwords do not match.";
            if (DatabaseService.FindUser(username) != null) return "Username already taken.";
            if (DatabaseService.FindUserByEmail(email) != null) return "Email already registered.";
            DatabaseService.CreateUser(username, email, password);
            return null;
        }

        public void Logout() => CurrentUser = null;
    }

    public class ProductService
    {
        public List<ProductPriceView> Search(string query, string sortBy = "price", string category = "")
            => DatabaseService.SearchPrices(query, sortBy, category);

        public List<ProductPriceView> GetPricesForProduct(int productId)
            => DatabaseService.GetPricesForProduct(productId);

        public List<string> GetCategories() => DatabaseService.GetCategories();
        public List<Store>  GetStores()     => DatabaseService.GetStores();

        public bool IsFavorite(int userId, int productId)
            => DatabaseService.IsFavorite(userId, productId);

        public string ToggleFavorite(int userId, int productId)
        {
            if (DatabaseService.IsFavorite(userId, productId))
            { DatabaseService.RemoveFavorite(userId, productId); return "Removed from favorites."; }
            DatabaseService.AddFavorite(userId, productId);
            return "Added to favorites!";
        }

        public List<ProductPriceView> GetFavorites(int userId)
            => DatabaseService.GetFavoriteProducts(userId);

        public void TrackView(int userId, int productId)
            => DatabaseService.TrackView(userId, productId);

        public List<ProductPriceView> GetRecentlyViewed(int userId)
            => DatabaseService.GetRecentlyViewed(userId);

        public void SaveFavoriteDetails(int userId, int productId, string note, string reminderDate, string labelName, string reminderTime)
            => DatabaseService.SaveFavoriteDetails(userId, productId, note, reminderDate, labelName, reminderTime);
    }
}
