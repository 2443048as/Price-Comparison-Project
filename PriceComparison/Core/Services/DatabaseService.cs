using Microsoft.Data.SqlClient;
using PriceComparison.Core.Models;

namespace PriceComparison.Core.Services
{
    public static class DatabaseService
    {
        private const string MasterCs =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;";
        public const string ConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PriceComparison2;Integrated Security=True;";

        public static void Initialize()
        {
            EnsureDatabase();
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();
            CreateTables(conn);
            SeedData(conn);
        }

        private static void EnsureDatabase()
        {
            using var conn = new SqlConnection(MasterCs);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PriceComparison2')
                CREATE DATABASE PriceComparison2;";
            cmd.ExecuteNonQuery();
        }

        private static void CreateTables(SqlConnection conn)
        {
            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(100) NOT NULL UNIQUE,
                    Email NVARCHAR(200) NOT NULL UNIQUE,
                    Password NVARCHAR(200) NOT NULL,
                    IsAdmin BIT NOT NULL DEFAULT 0
                );");

            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Stores' AND xtype='U')
                CREATE TABLE Stores (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Website NVARCHAR(300) NOT NULL
                );");

            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                CREATE TABLE Products (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(300) NOT NULL,
                    Category NVARCHAR(100) NOT NULL,
                    Brand NVARCHAR(100) NOT NULL DEFAULT '',
                    Description NVARCHAR(1000) NOT NULL DEFAULT '',
                    ImageEmoji NVARCHAR(10) NOT NULL DEFAULT '📦'
                );");

            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Prices' AND xtype='U')
                CREATE TABLE Prices (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ProductId INT NOT NULL REFERENCES Products(Id),
                    StoreId INT NOT NULL REFERENCES Stores(Id),
                    Price DECIMAL(18,2) NOT NULL,
                    OriginalPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Rating FLOAT NOT NULL DEFAULT 0,
                    ReviewCount INT NOT NULL DEFAULT 0,
                    ProductUrl NVARCHAR(500) NOT NULL DEFAULT '',
                    InStock BIT NOT NULL DEFAULT 1
                );");

            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Favorites' AND xtype='U')
                CREATE TABLE Favorites (
                    UserId INT NOT NULL REFERENCES Users(Id),
                    ProductId INT NOT NULL REFERENCES Products(Id),
                    Note NVARCHAR(500) NOT NULL DEFAULT '',
                    LabelName NVARCHAR(100) NOT NULL DEFAULT '',
                    ReminderDate NVARCHAR(20) NOT NULL DEFAULT '',
                    ReminderTime NVARCHAR(20) NOT NULL DEFAULT '',
                    PRIMARY KEY (UserId, ProductId)
                );");

            Exec(conn, @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RecentlyViewed' AND xtype='U')
                CREATE TABLE RecentlyViewed (
                    UserId INT NOT NULL REFERENCES Users(Id),
                    ProductId INT NOT NULL REFERENCES Products(Id),
                    ViewedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
                    PRIMARY KEY (UserId, ProductId)
                );");
        }

        private static void SeedData(SqlConnection conn)
        {
            var userCount  = Convert.ToInt32(Scalar(conn, "SELECT COUNT(*) FROM Users")  ?? 0);
            var storeCount = Convert.ToInt32(Scalar(conn, "SELECT COUNT(*) FROM Stores") ?? 0);
            if (userCount > 0 && storeCount > 0) return;

            if (userCount > 0 || storeCount > 0)
            {
                Exec(conn, "DELETE FROM RecentlyViewed;");
                Exec(conn, "DELETE FROM Favorites;");
                Exec(conn, "DELETE FROM Prices;");
                Exec(conn, "DELETE FROM Products;");
                Exec(conn, "DELETE FROM Stores;");
                Exec(conn, "DELETE FROM Users;");
                Exec(conn, "DBCC CHECKIDENT ('Stores',   RESEED, 0);");
                Exec(conn, "DBCC CHECKIDENT ('Products', RESEED, 0);");
                Exec(conn, "DBCC CHECKIDENT ('Prices',   RESEED, 0);");
                Exec(conn, "DBCC CHECKIDENT ('Users',    RESEED, 0);");
            }

            Exec(conn, "INSERT INTO Users (Username,Email,Password,IsAdmin) VALUES ('admin','admin@pricecomp.com','Admin123!',1);");
            Exec(conn, "INSERT INTO Users (Username,Email,Password,IsAdmin) VALUES ('demo','demo@pricecomp.com','demo123',0);");

            int amazon   = InsertStore(conn, "Amazon.in",        "https://amazon.in");
            int flipkart = InsertStore(conn, "Flipkart",         "https://flipkart.com");
            int croma    = InsertStore(conn, "Croma",            "https://croma.com");
            int reliance = InsertStore(conn, "Reliance Digital", "https://reliancedigital.in");
            int vijay    = InsertStore(conn, "Vijay Sales",      "https://vijaysales.com");
            int myntra   = InsertStore(conn, "Myntra",           "https://myntra.com");
            int meesho   = InsertStore(conn, "Meesho",           "https://meesho.com");

            // ── SMARTPHONES ──
            SeedProduct(conn, "Samsung Galaxy S24 Ultra", "Smartphones", "Samsung", "🤳",
                "6.8\" QHD+ Dynamic AMOLED, Snapdragon 8 Gen 3, 200MP camera, S Pen included, 5000mAh battery",
                new[] {
                    (amazon,   119999m, 134999m, 4.7, 18400, "https://www.amazon.in/dp/B0CMDRKM6G", true),
                    (flipkart, 117999m, 134999m, 4.7, 18400, "https://www.flipkart.com/samsung-galaxy-s24-ultra", true),
                    (croma,    121990m, 134999m, 4.7, 18400, "https://www.croma.com/samsung-s24-ultra", true),
                    (reliance, 119990m, 134999m, 4.7, 18400, "https://www.reliancedigital.in/samsung-s24-ultra", true),
                });
            SeedProduct(conn, "Apple iPhone 15 Pro Max", "Smartphones", "Apple", "📱",
                "6.7\" Super Retina XDR, A17 Pro chip, 48MP triple camera, Titanium design, USB-C",
                new[] {
                    (amazon,   159900m, 174900m, 4.8, 22100, "https://www.amazon.in/dp/B0CHX2FMXR", true),
                    (flipkart, 158900m, 174900m, 4.8, 22100, "https://www.flipkart.com/apple-iphone-15-pro-max", true),
                    (reliance, 161900m, 174900m, 4.8, 22100, "https://www.reliancedigital.in/iphone-15-pro-max", false),
                    (croma,    159900m, 174900m, 4.8, 22100, "https://www.croma.com/apple-iphone-15-pro-max", true),
                });
            SeedProduct(conn, "OnePlus 12 5G", "Smartphones", "OnePlus", "📲",
                "6.82\" LTPO AMOLED, Snapdragon 8 Gen 3, 50MP Hasselblad camera, 100W fast charging",
                new[] {
                    (amazon,   64999m, 69999m, 4.6, 9800, "https://www.amazon.in/dp/B0CRJD9MV5", true),
                    (flipkart, 63999m, 69999m, 4.6, 9800, "https://www.flipkart.com/oneplus-12", true),
                    (reliance, 64999m, 69999m, 4.6, 9800, "https://www.reliancedigital.in/oneplus-12", true),
                    (croma,    65990m, 69999m, 4.6, 9800, "https://www.croma.com/oneplus-12", true),
                });
            SeedProduct(conn, "Google Pixel 8 Pro", "Smartphones", "Google", "📡",
                "6.7\" LTPO OLED, Google Tensor G3, 50MP pro camera, 7 years OS updates, AI features",
                new[] {
                    (amazon,   84999m, 106999m, 4.5, 6200, "https://www.amazon.in/dp/B0CHW22ZRY", true),
                    (flipkart, 82999m, 106999m, 4.5, 6200, "https://www.flipkart.com/google-pixel-8-pro", true),
                    (croma,    86990m, 106999m, 4.5, 6200, "https://www.croma.com/google-pixel-8-pro", true),
                });
            SeedProduct(conn, "Xiaomi 14 Ultra", "Smartphones", "Xiaomi", "🔭",
                "6.73\" AMOLED, Snapdragon 8 Gen 3, Leica 50MP quad camera, 5000mAh, 90W wired",
                new[] {
                    (amazon,   99999m, 109999m, 4.6, 4300, "https://www.amazon.in/dp/xiaomi14ultra", true),
                    (flipkart, 97999m, 109999m, 4.6, 4300, "https://www.flipkart.com/xiaomi-14-ultra", true),
                    (reliance, 99990m, 109999m, 4.6, 4300, "https://www.reliancedigital.in/xiaomi14ultra", false),
                });
            SeedProduct(conn, "Nothing Phone (2a)", "Smartphones", "Nothing", "💡",
                "6.7\" AMOLED 120Hz, MediaTek Dimensity 7200 Pro, Glyph Interface, 50MP dual camera",
                new[] {
                    (amazon,   23999m, 27999m, 4.4, 8700, "https://www.amazon.in/dp/nothingphone2a", true),
                    (flipkart, 22999m, 27999m, 4.4, 8700, "https://www.flipkart.com/nothing-phone-2a", true),
                    (vijay,    24500m, 27999m, 4.4, 8700, "https://www.vijaysales.com/nothing-phone-2a", true),
                });

            // ── LAPTOPS ──
            SeedProduct(conn, "Apple MacBook Air M3 15\"", "Laptops", "Apple", "💻",
                "15.3\" Liquid Retina, M3 chip 8-core GPU, 8GB RAM, 256GB SSD, 18hr battery, fanless",
                new[] {
                    (amazon,   114900m, 129900m, 4.9, 2100, "https://www.amazon.in/dp/B0CX23V2ZK", true),
                    (flipkart, 113990m, 129900m, 4.9, 2100, "https://www.flipkart.com/macbook-air-m3", true),
                    (croma,    114990m, 129900m, 4.9, 2100, "https://www.croma.com/macbook-air-m3", true),
                    (reliance, 115900m, 129900m, 4.9, 2100, "https://www.reliancedigital.in/macbook-air-m3", false),
                });
            SeedProduct(conn, "Dell XPS 15 9530", "Laptops", "Dell", "🖥️",
                "15.6\" OLED 3.5K touch, Intel i7-13700H, RTX 4060, 16GB RAM, 512GB SSD, CNC aluminium",
                new[] {
                    (amazon,   159990m, 189990m, 4.7, 1340, "https://www.amazon.in/dp/dellxps15", true),
                    (flipkart, 157990m, 189990m, 4.7, 1340, "https://www.flipkart.com/dell-xps-15", true),
                    (croma,    161990m, 189990m, 4.7, 1340, "https://www.croma.com/dell-xps-15", true),
                });
            SeedProduct(conn, "ASUS ROG Zephyrus G14", "Laptops", "ASUS", "🎮",
                "14\" QHD 165Hz, Ryzen 9 7940HS, RTX 4070, 16GB DDR5, 1TB SSD, AniMe Matrix™ lid",
                new[] {
                    (amazon,   139990m, 164990m, 4.7, 2870, "https://www.amazon.in/dp/rogzephyrusg14", true),
                    (flipkart, 137990m, 164990m, 4.7, 2870, "https://www.flipkart.com/asus-rog-zephyrus-g14", true),
                    (vijay,    141500m, 164990m, 4.7, 2870, "https://www.vijaysales.com/asus-rog-g14", false),
                });
            SeedProduct(conn, "Lenovo ThinkPad X1 Carbon Gen 12", "Laptops", "Lenovo", "⌨️",
                "14\" IPS 2.8K OLED, Intel i7-1355U, 32GB LPDDR5, 1TB SSD, 15hr battery, MIL-SPEC",
                new[] {
                    (amazon,   179990m, 199990m, 4.6, 890, "https://www.amazon.in/dp/thinkpadx1carbon", true),
                    (flipkart, 177990m, 199990m, 4.6, 890, "https://www.flipkart.com/lenovo-thinkpad-x1", true),
                    (croma,    181990m, 199990m, 4.6, 890, "https://www.croma.com/thinkpad-x1-carbon", false),
                });
            SeedProduct(conn, "HP Spectre x360 14", "Laptops", "HP", "🔄",
                "14\" 2.8K OLED 120Hz touch, Intel i7-1355U, 16GB RAM, 1TB SSD, 2-in-1 convertible",
                new[] {
                    (amazon,   139990m, 159990m, 4.5, 1120, "https://www.amazon.in/dp/hpspectrex360", true),
                    (flipkart, 137990m, 159990m, 4.5, 1120, "https://www.flipkart.com/hp-spectre-x360", true),
                    (vijay,    141000m, 159990m, 4.5, 1120, "https://www.vijaysales.com/hp-spectre-x360", true),
                });

            // ── ELECTRONICS / AUDIO ──
            SeedProduct(conn, "Sony WH-1000XM5 Headphones", "Audio", "Sony", "🎧",
                "Industry-leading ANC, 30hr battery, multipoint connect, speak-to-chat, foldable design",
                new[] {
                    (amazon,   26990m, 34990m, 4.8, 12450, "https://www.amazon.in/dp/B09XS7JWHH", true),
                    (flipkart, 27990m, 34990m, 4.8, 12450, "https://www.flipkart.com/sony-wh-1000xm5", true),
                    (croma,    28490m, 34990m, 4.8, 12450, "https://www.croma.com/sony-wh1000xm5", true),
                    (reliance, 27490m, 34990m, 4.8, 12450, "https://www.reliancedigital.in/sony-wh1000xm5", true),
                });
            SeedProduct(conn, "Apple AirPods Pro (2nd Gen)", "Audio", "Apple", "🎵",
                "Active Noise Cancellation, Adaptive Transparency, Personalized Spatial Audio, H2 chip",
                new[] {
                    (amazon,   19900m, 26900m, 4.7, 8900, "https://www.amazon.in/dp/B0BDHWDR12", true),
                    (flipkart, 20999m, 26900m, 4.7, 8900, "https://www.flipkart.com/apple-airpods-pro", true),
                    (reliance, 19900m, 26900m, 4.7, 8900, "https://www.reliancedigital.in/airpods-pro", false),
                    (croma,    20490m, 26900m, 4.7, 8900, "https://www.croma.com/airpods-pro-2", true),
                });
            SeedProduct(conn, "boAt Airdopes 141 TWS Earbuds", "Audio", "boAt", "🎤",
                "42H playtime, ENx™ Tech for calls, BEAST™ mode, IPX4, instant connect, 10mm drivers",
                new[] {
                    (amazon,    1299m, 2990m, 4.3, 45000, "https://www.amazon.in/dp/B09FKW8NXB", true),
                    (flipkart,   999m, 2990m, 4.3, 45000, "https://www.flipkart.com/boat-airdopes-141", true),
                    (vijay,     1399m, 2990m, 4.3, 45000, "https://www.vijaysales.com/boat-airdopes-141", true),
                    (meesho,     899m, 2990m, 4.3, 45000, "https://www.meesho.com/boat-airdopes-141", true),
                });
            SeedProduct(conn, "JBL Flip 6 Bluetooth Speaker", "Audio", "JBL", "🔊",
                "IP67 waterproof, 12hr battery, Partyboost multi-speaker pairing, powerful bass",
                new[] {
                    (amazon,    9999m, 12999m, 4.6, 32000, "https://www.amazon.in/dp/jblflip6", true),
                    (flipkart,  9499m, 12999m, 4.6, 32000, "https://www.flipkart.com/jbl-flip-6", true),
                    (croma,    10490m, 12999m, 4.6, 32000, "https://www.croma.com/jbl-flip6", true),
                    (reliance,  9990m, 12999m, 4.6, 32000, "https://www.reliancedigital.in/jbl-flip6", true),
                });

            // ── TELEVISIONS ──
            SeedProduct(conn, "Samsung 65\" QLED 4K Smart TV", "Televisions", "Samsung", "📺",
                "Quantum Dot technology, Neo QLED 4K, Tizen OS, Object Tracking Sound+, Gaming Hub",
                new[] {
                    (amazon,   89999m, 119999m, 4.6, 3200, "https://www.amazon.in/dp/B0C4LNSVKH", true),
                    (flipkart, 87999m, 119999m, 4.6, 3200, "https://www.flipkart.com/samsung-65-qled", true),
                    (croma,    91990m, 119999m, 4.6, 3200, "https://www.croma.com/samsung-65-qled", true),
                    (reliance, 89990m, 119999m, 4.6, 3200, "https://www.reliancedigital.in/samsung-65-qled", true),
                    (vijay,    88900m, 119999m, 4.6, 3200, "https://www.vijaysales.com/samsung-65-qled", true),
                });
            SeedProduct(conn, "LG C3 55\" OLED 4K TV", "Televisions", "LG", "🎬",
                "Evo OLED panel, α9 Gen6 AI Processor, Dolby Vision IQ, 120Hz, 4 HDMI 2.1 ports",
                new[] {
                    (amazon,   124999m, 179990m, 4.8, 4500, "https://www.amazon.in/dp/lgc3oled55", true),
                    (flipkart, 122999m, 179990m, 4.8, 4500, "https://www.flipkart.com/lg-c3-oled", true),
                    (croma,    126990m, 179990m, 4.8, 4500, "https://www.croma.com/lg-c3-oled", true),
                    (reliance, 124990m, 179990m, 4.8, 4500, "https://www.reliancedigital.in/lg-c3-oled", false),
                });
            SeedProduct(conn, "Sony Bravia 50\" 4K Google TV", "Televisions", "Sony", "🖥",
                "TRILUMINOS Pro, Cognitive Processor XR, Dolby Atmos, Google TV built-in, BRAVIA CAM",
                new[] {
                    (amazon,   74990m, 94990m, 4.6, 2800, "https://www.amazon.in/dp/sonybravia50", true),
                    (flipkart, 72990m, 94990m, 4.6, 2800, "https://www.flipkart.com/sony-bravia-50", true),
                    (croma,    75990m, 94990m, 4.6, 2800, "https://www.croma.com/sony-bravia-50", true),
                    (vijay,    73900m, 94990m, 4.6, 2800, "https://www.vijaysales.com/sony-bravia-50", true),
                });

            // ── COMPUTER HARDWARE ──
            SeedProduct(conn, "NVIDIA RTX 4070 Graphics Card", "Computer Hardware", "NVIDIA", "🖱️",
                "12GB GDDR6X, DLSS 3, Ada Lovelace architecture, 4K gaming, ray tracing powerhouse",
                new[] {
                    (amazon,   52999m, 64990m, 4.7, 5600, "https://www.amazon.in/dp/B0BZY6DV9N", true),
                    (flipkart, 51499m, 64990m, 4.7, 5600, "https://www.flipkart.com/rtx-4070", true),
                    (vijay,    53500m, 64990m, 4.7, 5600, "https://www.vijaysales.com/rtx-4070", false),
                });
            SeedProduct(conn, "Samsung 980 Pro 1TB NVMe SSD", "Storage", "Samsung", "💾",
                "PCIe 4.0, 7000/5100 MB/s read/write, NVMe M.2, 600TBW, 5-year warranty",
                new[] {
                    (amazon,   8499m, 12999m, 4.8, 22000, "https://www.amazon.in/dp/B08RK2SR23", true),
                    (flipkart, 7999m, 12999m, 4.8, 22000, "https://www.flipkart.com/samsung-980-pro", true),
                    (vijay,    8799m, 12999m, 4.8, 22000, "https://www.vijaysales.com/samsung-980-pro", true),
                });

            // ── TABLETS ──
            SeedProduct(conn, "Apple iPad Air M2 (2024)", "Tablets", "Apple", "📋",
                "11\" Liquid Retina, M2 chip, 5G, Apple Pencil Pro support, USB-C, Magic Keyboard support",
                new[] {
                    (amazon,   59900m, 74900m, 4.8, 7800, "https://www.amazon.in/dp/B0D3J7G8X5", true),
                    (flipkart, 58999m, 74900m, 4.8, 7800, "https://www.flipkart.com/ipad-air-m2", true),
                    (reliance, 59900m, 74900m, 4.8, 7800, "https://www.reliancedigital.in/ipad-air-m2", false),
                    (croma,    60490m, 74900m, 4.8, 7800, "https://www.croma.com/ipad-air-m2", true),
                });
            SeedProduct(conn, "Samsung Galaxy Tab S9+", "Tablets", "Samsung", "📓",
                "12.4\" Super AMOLED, Snapdragon 8 Gen 2, IP68, 10090mAh, S Pen included, DeX mode",
                new[] {
                    (amazon,   82999m, 99999m, 4.7, 4300, "https://www.amazon.in/dp/samsungtabs9plus", true),
                    (flipkart, 81999m, 99999m, 4.7, 4300, "https://www.flipkart.com/samsung-galaxy-tab-s9-plus", true),
                    (croma,    84990m, 99999m, 4.7, 4300, "https://www.croma.com/samsung-tab-s9-plus", true),
                    (reliance, 83990m, 99999m, 4.7, 4300, "https://www.reliancedigital.in/samsung-tab-s9-plus", true),
                });

            // ── CAMERAS ──
            SeedProduct(conn, "Sony Alpha A7 IV Mirrorless Camera", "Cameras", "Sony", "📷",
                "33MP full-frame BSI CMOS, 4K60p video, IBIS, 10fps burst, dual card slots, weather seal",
                new[] {
                    (amazon,   259990m, 289990m, 4.8, 3400, "https://www.amazon.in/dp/sonyalpha7iv", true),
                    (flipkart, 254990m, 289990m, 4.8, 3400, "https://www.flipkart.com/sony-a7iv", true),
                    (croma,    261990m, 289990m, 4.8, 3400, "https://www.croma.com/sony-a7iv", false),
                });
            SeedProduct(conn, "Canon EOS R50 Mirrorless Camera", "Cameras", "Canon", "🎥",
                "24.2MP APS-C, Dual Pixel CMOS AF II, 4K video, 12fps, WiFi, perfect for beginners/vloggers",
                new[] {
                    (amazon,   74990m, 94990m, 4.6, 2100, "https://www.amazon.in/dp/canoneosR50", true),
                    (flipkart, 72990m, 94990m, 4.6, 2100, "https://www.flipkart.com/canon-eos-r50", true),
                    (croma,    75990m, 94990m, 4.6, 2100, "https://www.croma.com/canon-eos-r50", true),
                    (vijay,    73900m, 94990m, 4.6, 2100, "https://www.vijaysales.com/canon-eos-r50", true),
                });

            // ── HOME APPLIANCES ──
            SeedProduct(conn, "Dyson V15 Detect Vacuum", "Home Appliances", "Dyson", "🌀",
                "Laser Detect technology, piezo sensor counts dust, 60min runtime, HEPA filtration",
                new[] {
                    (amazon,   52900m, 69900m, 4.6, 4300, "https://www.amazon.in/dp/B08Y5PKJF9", true),
                    (flipkart, 51999m, 69900m, 4.6, 4300, "https://www.flipkart.com/dyson-v15", true),
                    (croma,    53490m, 69900m, 4.6, 4300, "https://www.croma.com/dyson-v15", true),
                    (reliance, 52490m, 69900m, 4.6, 4300, "https://www.reliancedigital.in/dyson-v15", false),
                });
            SeedProduct(conn, "Philips Air Fryer XXL HD9860", "Home Appliances", "Philips", "🍟",
                "7.3L capacity, Rapid Air technology, Fat Removal Technology, digital touchscreen, 16 presets",
                new[] {
                    (amazon,   12999m, 19995m, 4.5, 28000, "https://www.amazon.in/dp/philipsairfryerxxl", true),
                    (flipkart, 11999m, 19995m, 4.5, 28000, "https://www.flipkart.com/philips-air-fryer-xxl", true),
                    (croma,    13490m, 19995m, 4.5, 28000, "https://www.croma.com/philips-air-fryer-xxl", true),
                    (reliance, 12490m, 19995m, 4.5, 28000, "https://www.reliancedigital.in/philips-airfryer", true),
                });
            SeedProduct(conn, "iRobot Roomba j7+ Robot Vacuum", "Home Appliances", "iRobot", "🤖",
                "Obstacle avoidance AI, self-emptying base, smart mapping, Alexa/Google, PrecisionVision",
                new[] {
                    (amazon,   69999m, 84999m, 4.5, 3200, "https://www.amazon.in/dp/irobotroombaj7plus", true),
                    (flipkart, 67999m, 84999m, 4.5, 3200, "https://www.flipkart.com/irobot-roomba-j7plus", true),
                    (croma,    71990m, 84999m, 4.5, 3200, "https://www.croma.com/irobot-roomba-j7", false),
                });

            // ── WEARABLES ──
            SeedProduct(conn, "Apple Watch Ultra 2", "Wearables", "Apple", "⌚",
                "49mm titanium, microLED display, 60hr battery, Precision GPS, depth gauge, 100m water resistance",
                new[] {
                    (amazon,   89900m, 94900m, 4.8, 6700, "https://www.amazon.in/dp/applewatchultra2", true),
                    (flipkart, 88900m, 94900m, 4.8, 6700, "https://www.flipkart.com/apple-watch-ultra-2", true),
                    (croma,    90490m, 94900m, 4.8, 6700, "https://www.croma.com/apple-watch-ultra-2", true),
                    (reliance, 89900m, 94900m, 4.8, 6700, "https://www.reliancedigital.in/apple-watch-ultra-2", false),
                });
            SeedProduct(conn, "Samsung Galaxy Watch 6 Classic 47mm", "Wearables", "Samsung", "🕰️",
                "Rotating bezel, sapphire crystal, Advanced Sleep Coaching, body composition, ECG",
                new[] {
                    (amazon,   38999m, 49999m, 4.6, 5400, "https://www.amazon.in/dp/samsunggalaxywatch6classic", true),
                    (flipkart, 37999m, 49999m, 4.6, 5400, "https://www.flipkart.com/samsung-galaxy-watch-6-classic", true),
                    (croma,    39990m, 49999m, 4.6, 5400, "https://www.croma.com/samsung-galaxy-watch-6-classic", true),
                    (reliance, 38990m, 49999m, 4.6, 5400, "https://www.reliancedigital.in/samsung-gw6-classic", true),
                });
            SeedProduct(conn, "Fitbit Charge 6", "Wearables", "Fitbit", "💪",
                "Google Maps, YouTube Music, ECG, skin temperature, 24/7 heart rate, 7-day battery, NFC",
                new[] {
                    (amazon,   14999m, 19999m, 4.3, 8900, "https://www.amazon.in/dp/fitbitcharge6", true),
                    (flipkart, 13999m, 19999m, 4.3, 8900, "https://www.flipkart.com/fitbit-charge-6", true),
                    (croma,    15490m, 19999m, 4.3, 8900, "https://www.croma.com/fitbit-charge-6", true),
                });

            // ── DRONES ──
            SeedProduct(conn, "DJI Mini 4 Pro Drone", "Drones", "DJI", "🚁",
                "4K/60fps, omnidirectional obstacle sensing, 34min flight, ActiveTrack 360, under 249g",
                new[] {
                    (amazon,   74999m, 84999m, 4.7, 1900, "https://www.amazon.in/dp/B0CGJFXKFS", true),
                    (flipkart, 73999m, 84999m, 4.7, 1900, "https://www.flipkart.com/dji-mini-4-pro", true),
                    (vijay,    75500m, 84999m, 4.7, 1900, "https://www.vijaysales.com/dji-mini-4-pro", false),
                });

            // ── PERIPHERALS ──
            SeedProduct(conn, "Logitech MX Master 3S Mouse", "Peripherals", "Logitech", "🖱",
                "8K DPI, MagSpeed scroll, Quiet clicks, 3-device BT, USB-C, 70-day battery, works on glass",
                new[] {
                    (amazon,    8495m, 11995m, 4.7, 15200, "https://www.amazon.in/dp/B09HM94VDS", true),
                    (flipkart,  8999m, 11995m, 4.7, 15200, "https://www.flipkart.com/logitech-mx-master-3s", true),
                    (reliance,  8795m, 11995m, 4.7, 15200, "https://www.reliancedigital.in/mx-master3s", true),
                    (vijay,     8900m, 11995m, 4.7, 15200, "https://www.vijaysales.com/logitech-mx-master-3s", true),
                });
            SeedProduct(conn, "Keychron Q1 Pro Mechanical Keyboard", "Peripherals", "Keychron", "⌨",
                "QMK/VIA, Bluetooth 5.1 + USB-C, Gasket mount, Aluminum body, hot-swappable, RGB backlit",
                new[] {
                    (amazon,   16999m, 19999m, 4.6, 3400, "https://www.amazon.in/dp/keychornq1pro", true),
                    (flipkart, 15999m, 19999m, 4.6, 3400, "https://www.flipkart.com/keychron-q1-pro", true),
                    (vijay,    17500m, 19999m, 4.6, 3400, "https://www.vijaysales.com/keychron-q1-pro", true),
                });

            // ── GAMING ──
            SeedProduct(conn, "PlayStation 5 Console", "Gaming", "Sony", "🎮",
                "Custom 825GB SSD, DualSense haptic controller, 4K@120fps, ray tracing, 3D Audio, disc drive",
                new[] {
                    (amazon,   54990m, 54990m, 4.9, 31000, "https://www.amazon.in/dp/ps5console", true),
                    (flipkart, 54990m, 54990m, 4.9, 31000, "https://www.flipkart.com/ps5-console", true),
                    (croma,    54990m, 54990m, 4.9, 31000, "https://www.croma.com/ps5", false),
                    (reliance, 54990m, 54990m, 4.9, 31000, "https://www.reliancedigital.in/ps5", true),
                });
            SeedProduct(conn, "Xbox Series X Console", "Gaming", "Microsoft", "🕹️",
                "12 teraflops GPU, 1TB custom NVMe SSD, 4K@60fps, Quick Resume, Game Pass ready",
                new[] {
                    (amazon,   51990m, 51990m, 4.8, 18400, "https://www.amazon.in/dp/xboxseriesx", true),
                    (flipkart, 51990m, 51990m, 4.8, 18400, "https://www.flipkart.com/xbox-series-x", true),
                    (croma,    51990m, 51990m, 4.8, 18400, "https://www.croma.com/xbox-series-x", true),
                    (vijay,    51990m, 51990m, 4.8, 18400, "https://www.vijaysales.com/xbox-series-x", false),
                });
        }

        private static int InsertStore(SqlConnection conn, string name, string website)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"INSERT INTO Stores (Name,Website) VALUES (N'{Esc(name)}',N'{Esc(website)}'); SELECT SCOPE_IDENTITY();";
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }

        private static void SeedProduct(SqlConnection conn, string name, string category,
            string brand, string emoji, string description,
            (int storeId, decimal price, decimal origPrice, double rating, int reviews, string url, bool inStock)[] rows)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"INSERT INTO Products (Name,Category,Brand,Description,ImageEmoji) VALUES (N'{Esc(name)}',N'{Esc(category)}',N'{Esc(brand)}',N'{Esc(description)}',N'{emoji}'); SELECT SCOPE_IDENTITY();";
            var pid = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            foreach (var (sid, price, origPrice, rating, reviews, url, inStock) in rows)
                Exec(conn, $"INSERT INTO Prices (ProductId,StoreId,Price,OriginalPrice,Rating,ReviewCount,ProductUrl,InStock) " +
                           $"VALUES ({pid},{sid},{price},{origPrice},{rating},{reviews},N'{Esc(url)}',{(inStock?1:0)});");
        }

        // ── User CRUD ──
        public static User? FindUser(string username)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "SELECT Id,Username,Email,Password,IsAdmin FROM Users WHERE Username=@u", ("@u", username.Trim()));
            using var r = cmd.ExecuteReader();
            return r.Read() ? ReadUser(r) : null;
        }

        public static User? FindUserByEmail(string email)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "SELECT Id,Username,Email,Password,IsAdmin FROM Users WHERE Email=@e", ("@e", email.Trim()));
            using var r = cmd.ExecuteReader();
            return r.Read() ? ReadUser(r) : null;
        }

        public static User CreateUser(string username, string email, string password, bool isAdmin = false)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn,
                "INSERT INTO Users (Username,Email,Password,IsAdmin) VALUES (@u,@e,@p,@a); SELECT SCOPE_IDENTITY();",
                ("@u", username.Trim()), ("@e", email.Trim()), ("@p", password), ("@a", isAdmin ? 1 : 0));
            var id = Convert.ToInt32(cmd.ExecuteScalar());
            return new User { Id = id, Username = username.Trim(), Email = email.Trim(), Password = password, IsAdmin = isAdmin };
        }

        public static List<User> GetAllUsers()
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,Username,Email,Password,IsAdmin FROM Users ORDER BY Id;";
            using var r = cmd.ExecuteReader();
            var list = new List<User>();
            while (r.Read()) list.Add(ReadUser(r));
            return list;
        }

        public static void UpdateUser(User u)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "UPDATE Users SET Username=@u,Email=@e,Password=@p,IsAdmin=@a WHERE Id=@id",
                ("@u", u.Username), ("@e", u.Email), ("@p", u.Password), ("@a", u.IsAdmin ? 1 : 0), ("@id", u.Id));
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(int userId)
        {
            using var conn = Open();
            Exec(conn, $"DELETE FROM Favorites      WHERE UserId={userId};");
            Exec(conn, $"DELETE FROM RecentlyViewed WHERE UserId={userId};");
            Exec(conn, $"DELETE FROM Users          WHERE Id={userId};");
        }

        // ── Products ──
        public static List<ProductPriceView> SearchPrices(string query, string sortBy, string category)
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            var sql = @"SELECT pr.Id, p.Id, p.Name, p.Category, s.Name, pr.Price, pr.Rating, pr.ReviewCount,
                               pr.ProductUrl, pr.InStock, p.Brand, p.Description, p.ImageEmoji, pr.OriginalPrice
                        FROM Prices pr
                        JOIN Products p ON p.Id = pr.ProductId
                        JOIN Stores   s ON s.Id = pr.StoreId
                        WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(query))
            {
                sql += " AND (LOWER(p.Name) LIKE @q OR LOWER(p.Category) LIKE @q OR LOWER(p.Brand) LIKE @q)";
                cmd.Parameters.AddWithValue("@q", $"%{query.Trim().ToLowerInvariant()}%");
            }
            if (!string.IsNullOrEmpty(category) && category != "All Categories")
            {
                sql += " AND p.Category = @cat";
                cmd.Parameters.AddWithValue("@cat", category);
            }
            sql += sortBy switch {
                "rating"    => " ORDER BY pr.Rating DESC, pr.Price ASC",
                "store"     => " ORDER BY s.Name ASC",
                "priceDesc" => " ORDER BY pr.Price DESC",
                _           => " ORDER BY pr.Price ASC",
            };
            cmd.CommandText = sql;
            using var r = cmd.ExecuteReader();
            var list = new List<ProductPriceView>();
            while (r.Read()) list.Add(ReadPriceView(r));
            return list;
        }

        public static List<ProductPriceView> GetPricesForProduct(int productId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, @"SELECT pr.Id, p.Id, p.Name, p.Category, s.Name, pr.Price, pr.Rating,
                               pr.ReviewCount, pr.ProductUrl, pr.InStock, p.Brand, p.Description, p.ImageEmoji, pr.OriginalPrice
                        FROM Prices pr
                        JOIN Products p ON p.Id = pr.ProductId
                        JOIN Stores   s ON s.Id = pr.StoreId
                        WHERE p.Id = @pid ORDER BY pr.Price", ("@pid", productId));
            using var r = cmd.ExecuteReader();
            var list = new List<ProductPriceView>();
            while (r.Read()) list.Add(ReadPriceView(r));
            return list;
        }

        public static List<string> GetCategories()
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = "SELECT DISTINCT Category FROM Products ORDER BY Category;";
            using var r = cmd.ExecuteReader();
            var list = new List<string> { "All Categories" };
            while (r.Read()) list.Add(r.GetString(0));
            return list;
        }

        public static List<Store> GetStores()
        {
            using var conn = Open();
            using var cmd  = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,Name,Website FROM Stores ORDER BY Name;";
            using var r = cmd.ExecuteReader();
            var list = new List<Store>();
            while (r.Read()) list.Add(new Store { Id=r.GetInt32(0), Name=r.GetString(1), Website=r.GetString(2) });
            return list;
        }

        public static int AddProduct(string name, string category, string brand = "", string description = "", string emoji = "📦")
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "INSERT INTO Products (Name,Category,Brand,Description,ImageEmoji) VALUES (@n,@c,@b,@d,@e); SELECT SCOPE_IDENTITY();",
                ("@n", name), ("@c", category), ("@b", brand), ("@d", description), ("@e", emoji));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void UpdateProduct(int id, string name, string category)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "UPDATE Products SET Name=@n, Category=@c WHERE Id=@id",
                ("@n", name), ("@c", category), ("@id", id));
            cmd.ExecuteNonQuery();
        }

        public static void DeleteProduct(int productId)
        {
            using var conn = Open();
            Exec(conn, $"DELETE FROM Favorites      WHERE ProductId={productId};");
            Exec(conn, $"DELETE FROM RecentlyViewed WHERE ProductId={productId};");
            Exec(conn, $"DELETE FROM Prices         WHERE ProductId={productId};");
            Exec(conn, $"DELETE FROM Products       WHERE Id={productId};");
        }

        public static int AddPrice(int productId, int storeId, decimal price, double rating, int reviewCount, string url, bool inStock, decimal originalPrice = 0)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn,
                "INSERT INTO Prices (ProductId,StoreId,Price,OriginalPrice,Rating,ReviewCount,ProductUrl,InStock) VALUES (@pid,@sid,@price,@op,@rat,@rev,@url,@stock); SELECT SCOPE_IDENTITY();",
                ("@pid", productId), ("@sid", storeId), ("@price", price), ("@op", originalPrice),
                ("@rat", rating), ("@rev", reviewCount), ("@url", url), ("@stock", inStock ? 1 : 0));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void DeletePrice(int priceId)
        {
            using var conn = Open();
            Exec(conn, $"DELETE FROM Prices WHERE Id={priceId};");
        }

        // ── Favorites ──
        public static bool IsFavorite(int userId, int productId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "SELECT COUNT(*) FROM Favorites WHERE UserId=@u AND ProductId=@p", ("@u", userId), ("@p", productId));
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0) > 0;
        }

        public static void AddFavorite(int userId, int productId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "IF NOT EXISTS (SELECT 1 FROM Favorites WHERE UserId=@u AND ProductId=@p) INSERT INTO Favorites (UserId,ProductId) VALUES (@u,@p);",
                ("@u", userId), ("@p", productId));
            cmd.ExecuteNonQuery();
        }

        public static void RemoveFavorite(int userId, int productId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "DELETE FROM Favorites WHERE UserId=@u AND ProductId=@p", ("@u", userId), ("@p", productId));
            cmd.ExecuteNonQuery();
        }

        public static FavoriteItem? GetFavorite(int userId, int productId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, "SELECT UserId,ProductId,Note,LabelName,ReminderDate,ReminderTime FROM Favorites WHERE UserId=@u AND ProductId=@p",
                ("@u", userId), ("@p", productId));
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new FavoriteItem {
                UserId=r.GetInt32(0), ProductId=r.GetInt32(1),
                Note=r.IsDBNull(2)?"":r.GetString(2), LabelName=r.IsDBNull(3)?"":r.GetString(3),
                ReminderDate=r.IsDBNull(4)?"":r.GetString(4), ReminderTime=r.IsDBNull(5)?"":r.GetString(5),
            };
        }

        public static void SaveFavoriteDetails(int userId, int productId, string note, string reminderDate, string labelName, string reminderTime)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, @"MERGE Favorites AS target
                USING (SELECT @u AS UserId, @p AS ProductId) AS src
                ON target.UserId=src.UserId AND target.ProductId=src.ProductId
                WHEN MATCHED THEN UPDATE SET Note=@n, LabelName=@l, ReminderDate=@rd, ReminderTime=@rt
                WHEN NOT MATCHED THEN INSERT (UserId,ProductId,Note,LabelName,ReminderDate,ReminderTime) VALUES (@u,@p,@n,@l,@rd,@rt);",
                ("@u", userId), ("@p", productId), ("@n", note), ("@l", labelName), ("@rd", reminderDate), ("@rt", reminderTime));
            cmd.ExecuteNonQuery();
        }

        public static List<ProductPriceView> GetFavoriteProducts(int userId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, @"SELECT pr.Id, p.Id, p.Name, p.Category, s.Name, pr.Price, pr.Rating,
                               pr.ReviewCount, pr.ProductUrl, pr.InStock, p.Brand, p.Description, p.ImageEmoji,
                               pr.OriginalPrice, f.Note, f.LabelName, f.ReminderDate, f.ReminderTime
                        FROM Favorites f
                        JOIN Products p  ON p.Id  = f.ProductId
                        JOIN Prices   pr ON pr.ProductId = p.Id
                            AND pr.Price = (SELECT MIN(pr2.Price) FROM Prices pr2 WHERE pr2.ProductId=p.Id)
                        JOIN Stores   s  ON s.Id  = pr.StoreId
                        WHERE f.UserId = @u", ("@u", userId));
            using var r = cmd.ExecuteReader();
            var list = new List<ProductPriceView>();
            while (r.Read())
            {
                var v = ReadPriceView(r);
                v.Note=r.IsDBNull(14)?"":r.GetString(14); v.LabelName=r.IsDBNull(15)?"":r.GetString(15);
                v.ReminderDate=r.IsDBNull(16)?"":r.GetString(16); v.ReminderTime=r.IsDBNull(17)?"":r.GetString(17);
                list.Add(v);
            }
            return list;
        }

        // ── Recently Viewed ──
        public static void TrackView(int userId, int productId)
        {
            using var conn = Open();
            using var cmd = cmd_(conn, @"MERGE RecentlyViewed AS target
                USING (SELECT @u AS UserId, @p AS ProductId) AS src
                ON target.UserId=src.UserId AND target.ProductId=src.ProductId
                WHEN MATCHED THEN UPDATE SET ViewedAt=GETDATE()
                WHEN NOT MATCHED THEN INSERT (UserId,ProductId,ViewedAt) VALUES (@u,@p,GETDATE());",
                ("@u", userId), ("@p", productId));
            cmd.ExecuteNonQuery();
            using var trim = cmd_(conn, @"DELETE FROM RecentlyViewed WHERE UserId=@u AND ProductId NOT IN (
                    SELECT TOP 10 ProductId FROM RecentlyViewed WHERE UserId=@u ORDER BY ViewedAt DESC);", ("@u", userId));
            trim.ExecuteNonQuery();
        }

        public static List<ProductPriceView> GetRecentlyViewed(int userId)
        {
            using var conn = Open();
            using var cmd  = cmd_(conn, @"SELECT TOP 10 pr.Id, p.Id, p.Name, p.Category, s.Name, pr.Price, pr.Rating,
                               pr.ReviewCount, pr.ProductUrl, pr.InStock, p.Brand, p.Description, p.ImageEmoji, pr.OriginalPrice
                        FROM RecentlyViewed rv
                        JOIN Products p  ON p.Id  = rv.ProductId
                        JOIN Prices   pr ON pr.ProductId = p.Id
                            AND pr.Price = (SELECT MIN(pr2.Price) FROM Prices pr2 WHERE pr2.ProductId=p.Id)
                        JOIN Stores   s  ON s.Id  = pr.StoreId
                        WHERE rv.UserId = @u ORDER BY rv.ViewedAt DESC", ("@u", userId));
            using var r = cmd.ExecuteReader();
            var list = new List<ProductPriceView>();
            while (r.Read()) list.Add(ReadPriceView(r));
            return list;
        }

        // ── Helpers ──
        private static SqlConnection Open() { var c = new SqlConnection(ConnectionString); c.Open(); return c; }
        private static void Exec(SqlConnection conn, string sql) { using var cmd = conn.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }
        private static object? Scalar(SqlConnection conn, string sql) { using var cmd = conn.CreateCommand(); cmd.CommandText = sql; return cmd.ExecuteScalar(); }

        private static SqlCommand cmd_(SqlConnection conn, string sql, params (string name, object? value)[] parms)
        {
            var cmd = conn.CreateCommand(); cmd.CommandText = sql;
            foreach (var (n, v) in parms) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
            return cmd;
        }

        private static User ReadUser(SqlDataReader r) => new() {
            Id=r.GetInt32(0), Username=r.GetString(1), Email=r.GetString(2), Password=r.GetString(3), IsAdmin=r.GetBoolean(4) };

        private static ProductPriceView ReadPriceView(SqlDataReader r) => new() {
            PriceId=r.GetInt32(0), ProductId=r.GetInt32(1), ProductName=r.GetString(2), Category=r.GetString(3),
            StoreName=r.GetString(4), Price=r.GetDecimal(5), Rating=r.GetDouble(6), ReviewCount=r.GetInt32(7),
            ProductUrl=r.IsDBNull(8)?"":r.GetString(8), InStock=r.GetBoolean(9),
            Brand=r.IsDBNull(10)?"":r.GetString(10), Description=r.IsDBNull(11)?"":r.GetString(11),
            ImageEmoji=r.IsDBNull(12)?"📦":r.GetString(12), OriginalPrice=r.IsDBNull(13)?0:r.GetDecimal(13) };

        private static string Esc(string s) => s.Replace("'", "''");
    }
}
