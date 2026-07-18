using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class DashboardPage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;
        private readonly MainForm       _main;

        public DashboardPage(AuthService auth, ProductService svc, MainForm main)
        {
            _auth = auth; _svc = svc; _main = main;
            BackColor = AppTheme.Background;
            Dock = DockStyle.Fill;
            Build();
        }

        private void Build()
        {
            string user    = _auth.CurrentUser?.Username ?? "User";
            int    uid     = _auth.CurrentUser?.Id ?? 0;
            var    allP    = _svc.Search("").GroupBy(x => x.ProductId).ToList();
            var    stores  = _svc.GetStores();
            var    cats    = _svc.GetCategories().Count - 1; // minus "All Categories"
            var    favs    = _svc.GetFavorites(uid);
            var    recents = _svc.GetRecentlyViewed(uid);

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            // ── Welcome banner ──
            var banner = new Panel { Location = new Point(0, 0), Size = new Size(900, 88), BackColor = AppTheme.Primary };
            banner.Paint += (s, e) => {
                var g = e.Graphics;
                using var brush2 = new SolidBrush(Color.FromArgb(30, 255, 255, 255));
                g.FillEllipse(brush2, 700, -60, 200, 200);
                g.FillEllipse(brush2, 820, 20, 120, 120);
            };
            banner.Controls.Add(new Label { Text = $"Welcome back, {user}! 👋",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.White,
                AutoSize = true, Location = new Point(20, 14) });
            banner.Controls.Add(new Label { Text = "Find the best deals across India's top e-commerce stores",
                Font = AppTheme.FontBody, ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize = true, Location = new Point(20, 46) });

            var btnBrowse = new Button { Text = "🛍  Browse All Products", Size = new Size(190, 36), Location = new Point(660, 26) };
            btnBrowse.BackColor = Color.White; btnBrowse.ForeColor = AppTheme.Primary;
            btnBrowse.FlatStyle = FlatStyle.Flat; btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.Font = AppTheme.FontBold; btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.Click += (s, e) => _main.GoToBrowse();
            banner.Controls.Add(btnBrowse);
            scroll.Controls.Add(banner);

            // ── Stat cards row ──
            var statsRow = new FlowLayoutPanel { Location = new Point(0, 104), Size = new Size(900, 100),
                FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
            statsRow.Controls.Add(StatCard("📦", "Products",   allP.Count.ToString(),    AppTheme.Primary));
            statsRow.Controls.Add(StatCard("🏪", "Stores",     stores.Count.ToString(),  AppTheme.Accent));
            statsRow.Controls.Add(StatCard("🗂", "Categories", cats.ToString(),           AppTheme.Warning));
            statsRow.Controls.Add(StatCard("❤", "Favorites",  favs.Count.ToString(),     AppTheme.Danger));
            statsRow.Controls.Add(StatCard("🕐", "Recent",     recents.Count.ToString(), AppTheme.Success));
            scroll.Controls.Add(statsRow);

            // ── Category quick tiles ──
            scroll.Controls.Add(SectionLabel("Shop by Category", 220));
            var catFlow = new FlowLayoutPanel { Location = new Point(0, 250), Size = new Size(900, 120),
                FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
            var allCats = _svc.GetCategories().Where(c => c != "All Categories").Take(7).ToList();
            foreach (var cat in allCats)
                catFlow.Controls.Add(CatTile(cat));
            scroll.Controls.Add(catFlow);

            // ── Recently viewed ──
            if (recents.Count > 0)
            {
                scroll.Controls.Add(SectionLabel("🕐 Recently Viewed", 388));
                var recentFlow = new FlowLayoutPanel { Location = new Point(0, 418), Size = new Size(900, 110),
                    FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
                foreach (var p in recents.Take(5))
                    recentFlow.Controls.Add(MiniCard(p));
                scroll.Controls.Add(recentFlow);
            }

            // ── Favorites ──
            if (favs.Count > 0)
            {
                int favY = recents.Count > 0 ? 548 : 388;
                scroll.Controls.Add(SectionLabel("❤ Your Favorites", favY));
                var favFlow = new FlowLayoutPanel { Location = new Point(0, favY + 30), Size = new Size(900, 110),
                    FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
                foreach (var p in favs.Take(5))
                    favFlow.Controls.Add(MiniCard(p));
                scroll.Controls.Add(favFlow);
            }

            Controls.Add(scroll);
        }

        private Panel CatTile(string cat)
        {
            string icon = cat switch {
                "Smartphones"=>"📱","Laptops"=>"💻","Audio"=>"🎧","Televisions"=>"📺",
                "Computer Hardware"=>"🖱️","Storage"=>"💾","Tablets"=>"📋","Cameras"=>"📷",
                "Home Appliances"=>"🏠","Wearables"=>"⌚","Drones"=>"🚁","Peripherals"=>"⌨","Gaming"=>"🎮",_=>"📦"
            };
            var tile = new Panel { Size = new Size(112, 100), BackColor = AppTheme.Surface,
                Margin = new Padding(0, 0, 12, 0), Cursor = Cursors.Hand };
            tile.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(AppTheme.Border), 0, 0, tile.Width-1, tile.Height-1);
            tile.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI Emoji", 24f),
                Bounds = new Rectangle(0, 12, 112, 48), TextAlign = ContentAlignment.MiddleCenter });
            tile.Controls.Add(new Label { Text = cat.Length > 12 ? cat[..12]+"…" : cat,
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextPrimary,
                AutoSize = false, Bounds = new Rectangle(4, 64, 104, 30), TextAlign = ContentAlignment.TopCenter });
            tile.MouseEnter += (s, e) => { tile.BackColor = AppTheme.PrimaryLight; };
            tile.MouseLeave += (s, e) => { tile.BackColor = AppTheme.Surface; };
            string c = cat;
            tile.Click += (s, e) => _main.GoToBrowseCategory(c);
            foreach (Control ctrl in tile.Controls) ctrl.Click += (s, e) => _main.GoToBrowseCategory(c);
            return tile;
        }

        private Panel MiniCard(Core.Models.ProductPriceView p)
        {
            var card = new Panel { Size = new Size(168, 100), BackColor = AppTheme.Surface,
                Margin = new Padding(0, 0, 12, 0), Cursor = Cursors.Hand };
            card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(AppTheme.Border), 0, 0, card.Width-1, card.Height-1);
            card.Controls.Add(new Label { Text = p.ImageEmoji, Font = new Font("Segoe UI Emoji", 20f),
                Bounds = new Rectangle(4, 8, 40, 36), TextAlign = ContentAlignment.MiddleCenter });
            card.Controls.Add(new Label { Text = p.ProductName,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = AppTheme.TextPrimary,
                AutoSize = false, Bounds = new Rectangle(46, 8, 118, 36), MaximumSize = new Size(118, 40) });
            card.Controls.Add(new Label { Text = p.PriceDisplay,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = AppTheme.Primary,
                AutoSize = true, Location = new Point(10, 56) });
            card.Controls.Add(new Label { Text = p.StoreName,
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(10, 80) });
            card.MouseEnter += (s, e) => card.BackColor = AppTheme.PrimaryLight;
            card.MouseLeave += (s, e) => card.BackColor = AppTheme.Surface;
            int pid = p.ProductId;
            Action open = () => {
                _svc.TrackView(_auth.CurrentUser!.Id, pid);
                _main.GoToDetail(new ProductDetailPage(_auth, _svc, pid, () => _main.GoToBrowse()));
            };
            card.Click += (s, e) => open();
            foreach (Control c in card.Controls) c.Click += (s, e) => open();
            return card;
        }

        private static Label SectionLabel(string text, int y) =>
            new() { Text = text, Font = AppTheme.FontSubhead, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, y) };

        private static Panel StatCard(string icon, string label, string val, Color accent)
        {
            var card = new Panel { Width = 162, Height = 90, BackColor = AppTheme.Surface, Margin = new Padding(0, 0, 12, 0) };
            card.Paint += (s, e) => {
                e.Graphics.DrawRectangle(new Pen(AppTheme.Border), 0, 0, card.Width-1, card.Height-1);
                e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, 4, card.Height);
            };
            card.Controls.Add(new Label { Text = icon, Font = new Font("Segoe UI Emoji", 18f),
                ForeColor = accent, Bounds = new Rectangle(14, 12, 36, 34), TextAlign = ContentAlignment.MiddleCenter });
            card.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary, Bounds = new Rectangle(58, 10, 96, 34), TextAlign = ContentAlignment.MiddleLeft });
            card.Controls.Add(new Label { Text = label, Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                Bounds = new Rectangle(14, 54, 140, 22), TextAlign = ContentAlignment.MiddleLeft });
            return card;
        }
    }
}
