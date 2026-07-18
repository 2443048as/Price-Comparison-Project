using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    /// <summary>
    /// Main product catalog — shows category pills + product cards in a grid.
    /// Clicking a card opens ProductDetailPage.
    /// </summary>
    public class BrowsePage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;
        private readonly MainForm       _main;

        private TextBox      _tbSearch  = null!;
        private FlowLayoutPanel _catBar = null!;
        private FlowLayoutPanel _grid   = null!;
        private Label        _lblStatus = null!;
        private string       _activeCat = "All";
        private string       _searchQ   = "";
        private List<ProductPriceView> _allPrices = new();

        public BrowsePage(AuthService auth, ProductService svc, MainForm main)
        {
            _auth = auth; _svc = svc; _main = main;
            BackColor = AppTheme.Background;
            Dock = DockStyle.Fill;
            Build();
            LoadData();
        }

        private void Build()
        {
            // ── Header ──
            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.Transparent };
            header.Controls.Add(new Label {
                Text = "Browse Products", Font = AppTheme.FontHeading, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 6)
            });
            header.Controls.Add(new Label {
                Text = "Find the best prices across Amazon, Flipkart, Croma and more",
                Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(0, 34)
            });
            Controls.Add(header);

            // ── Search row ──
            var searchRow = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.Transparent };
            _tbSearch = new TextBox { PlaceholderText = "Search products, brands…", Location = new Point(0, 8), Size = new Size(340, 32) };
            AppTheme.StyleInput(_tbSearch);
            _tbSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _searchQ = _tbSearch.Text.Trim(); LoadData(); } };
            searchRow.Controls.Add(_tbSearch);

            var btnGo = new Button { Text = "🔍 Search", Location = new Point(350, 7), Size = new Size(100, 34) };
            AppTheme.StylePrimaryButton(btnGo);
            btnGo.Click += (s, e) => { _searchQ = _tbSearch.Text.Trim(); LoadData(); };
            searchRow.Controls.Add(btnGo);

            var btnClr = new Button { Text = "✕ Clear", Location = new Point(462, 7), Size = new Size(80, 34) };
            AppTheme.StyleSecondaryButton(btnClr);
            btnClr.Click += (s, e) => { _tbSearch.Clear(); _searchQ = ""; LoadData(); };
            searchRow.Controls.Add(btnClr);

            _lblStatus = new Label {
                Text = "Loading…", Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(560, 16)
            };
            searchRow.Controls.Add(_lblStatus);
            Controls.Add(searchRow);

            // ── Category pill bar ──
            _catBar = new FlowLayoutPanel {
                Dock = DockStyle.Top, Height = 42, AutoScroll = false,
                WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 0)
            };
            Controls.Add(_catBar);

            // ── Product grid (scrollable) ──
            _grid = new FlowLayoutPanel {
                Dock = DockStyle.Fill, AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, BackColor = AppTheme.Background,
                Padding = new Padding(0, 8, 0, 8)
            };
            Controls.Add(_grid);
        }

        private void LoadData()
        {
            _allPrices = _svc.Search(_searchQ);
            BuildCategoryPills();
            RenderCards();
        }

        private void BuildCategoryPills()
        {
            _catBar.Controls.Clear();
            var cats = new[] { "All" }.Concat(_allPrices.Select(p => p.Category).Distinct().OrderBy(c => c)).ToArray();

            foreach (var cat in cats)
            {
                bool active = cat == _activeCat;
                var pill = new Button {
                    Text      = cat == "All" ? "🏠 All" : CategoryIcon(cat) + " " + cat,
                    AutoSize  = false,
                    Size      = new Size(cat.Length * 8 + 40, 30),
                    Margin    = new Padding(0, 0, 8, 0),
                    FlatStyle = FlatStyle.Flat,
                    Cursor    = Cursors.Hand,
                    Font      = active ? AppTheme.FontBold : AppTheme.FontBody,
                    BackColor = active ? AppTheme.Primary : AppTheme.Surface,
                    ForeColor = active ? Color.White : AppTheme.TextPrimary,
                };
                pill.FlatAppearance.BorderColor = active ? AppTheme.Primary : AppTheme.Border;
                pill.FlatAppearance.BorderSize  = 1;
                string c = cat;
                pill.Click += (s, e) => { _activeCat = c; BuildCategoryPills(); RenderCards(); };
                _catBar.Controls.Add(pill);
            }
        }

        private void RenderCards()
        {
            _grid.SuspendLayout();
            _grid.Controls.Clear();

            var filtered = _activeCat == "All"
                ? _allPrices
                : _allPrices.Where(p => p.Category == _activeCat).ToList();

            var products = filtered
                .GroupBy(p => p.ProductId)
                .Select(g => {
                    var best = g.OrderBy(p => p.Price).First();
                    return (best, storeCount: g.Count());
                })
                .ToList();

            _lblStatus.Text = $"{products.Count} product{(products.Count == 1?"":"s")} found";

            if (products.Count == 0)
            {
                _grid.Controls.Add(new Label {
                    Text = "No products found. Try a different search or category.",
                    Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                    AutoSize = true, Margin = new Padding(20)
                });
            }
            else
            {
                foreach (var (p, storeCount) in products)
                    _grid.Controls.Add(BuildCard(p, storeCount));
            }

            _grid.ResumeLayout(true);
        }

        private Panel BuildCard(ProductPriceView p, int storeCount)
        {
            bool isFav = _svc.IsFavorite(_auth.CurrentUser!.Id, p.ProductId);

            var card = new Panel {
                Size      = new Size(230, 280),
                BackColor = AppTheme.Surface,
                Margin    = new Padding(0, 0, 14, 14),
                Cursor    = Cursors.Hand
            };

            // Shadow/border
            card.Paint += (s, e) => {
                var g = e.Graphics;
                using var pen = new Pen(AppTheme.Border);
                g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Discount badge (top-left)
            if (p.DiscountPct > 0)
            {
                var badge = new Label {
                    Text = $"{p.DiscountPct}% OFF",
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    ForeColor = Color.White, BackColor = AppTheme.Danger,
                    AutoSize = false, Size = new Size(58, 20),
                    Location = new Point(8, 8), TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(badge);
            }

            // Fav heart (top-right)
            var heartBtn = new Button {
                Text = isFav ? "❤" : "🤍",
                Font = new Font("Segoe UI Emoji", 13f),
                Size = new Size(32, 32),
                Location = new Point(190, 6),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                ForeColor = isFav ? AppTheme.Danger : AppTheme.TextMuted
            };
            heartBtn.FlatAppearance.BorderSize = 0;
            heartBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            int pid = p.ProductId;
            heartBtn.Click += (s, e) => {
                _svc.ToggleFavorite(_auth.CurrentUser!.Id, pid);
                bool nowFav = _svc.IsFavorite(_auth.CurrentUser!.Id, pid);
                heartBtn.Text = nowFav ? "❤" : "🤍";
                heartBtn.ForeColor = nowFav ? AppTheme.Danger : AppTheme.TextMuted;
            };
            card.Controls.Add(heartBtn);

            // Emoji image area
            var imgPanel = new Panel {
                Location  = new Point(0, 0),
                Size      = new Size(230, 110),
                BackColor = AppTheme.PrimaryLight
            };
            imgPanel.Controls.Add(new Label {
                Text = p.ImageEmoji, Font = new Font("Segoe UI Emoji", 38f),
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            card.Controls.Add(imgPanel);

            // Category label
            card.Controls.Add(new Label {
                Text = p.Category, Font = new Font("Segoe UI", 7.5f),
                ForeColor = AppTheme.Primary, AutoSize = true,
                Location = new Point(10, 118)
            });

            // Product name
            card.Controls.Add(new Label {
                Text = p.ProductName,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                AutoSize = false, Size = new Size(210, 40),
                Location = new Point(10, 134),
                MaximumSize = new Size(210, 40)
            });

            // Rating
            card.Controls.Add(new Label {
                Text = $"⭐ {p.Rating:F1}  ({p.ReviewCount:N0})",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(10, 178)
            });

            // Price
            card.Controls.Add(new Label {
                Text = p.PriceDisplay,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = AppTheme.Primary, AutoSize = true,
                Location = new Point(10, 196)
            });

            if (p.OriginalPrice > p.Price)
                card.Controls.Add(new Label {
                    Text = $"₹{p.OriginalPrice:N0}",
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = AppTheme.TextMuted, AutoSize = true,
                    Location = new Point(10, 222)
                });

            // Stores count
            card.Controls.Add(new Label {
                Text = $"🏪 {storeCount} store{(storeCount==1?"":"s")}",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(10, 238)
            });

            // Stock chip
            var stockChip = new Label {
                Text = p.InStock ? "✓ In Stock" : "✗ Out of Stock",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = p.InStock ? AppTheme.Success : AppTheme.Danger,
                BackColor = p.InStock ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226),
                AutoSize = false, Size = new Size(90, 18),
                Location = new Point(130, 238), TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(stockChip);

            // Click = open detail
            Action openDetail = () => {
                _svc.TrackView(_auth.CurrentUser!.Id, p.ProductId);
                _main.GoToDetail(new ProductDetailPage(_auth, _svc, p.ProductId, () => _main.GoToBrowse()));
            };
            card.Click += (s, e) => openDetail();
            imgPanel.Click += (s, e) => openDetail();
            foreach (Control c in card.Controls)
                if (c != heartBtn) c.Click += (s, e) => openDetail();

            // Hover highlight
            card.MouseEnter += (s, e) => { card.BackColor = AppTheme.PrimaryLight; card.Cursor = Cursors.Hand; };
            card.MouseLeave += (s, e) => card.BackColor = AppTheme.Surface;

            return card;
        }

        private static string CategoryIcon(string cat) => cat switch {
            "Smartphones"     => "📱",
            "Laptops"         => "💻",
            "Audio"           => "🎧",
            "Televisions"     => "📺",
            "Computer Hardware" => "🖱️",
            "Storage"         => "💾",
            "Tablets"         => "📋",
            "Cameras"         => "📷",
            "Home Appliances" => "🏠",
            "Wearables"       => "⌚",
            "Drones"          => "🚁",
            "Peripherals"     => "⌨",
            "Gaming"          => "🎮",
            _                 => "📦"
        };
    }
}
