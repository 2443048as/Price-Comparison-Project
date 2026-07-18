using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    /// <summary>
    /// Full product detail + price comparison page.
    /// Shows product info, discount, all store prices ranked, and a bar chart comparison.
    /// </summary>
    public class ProductDetailPage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;
        private readonly Action         _onBack;
        private readonly int            _productId;
        private List<ProductPriceView>  _prices = new();
        private Button                  _btnFav = null!;

        public ProductDetailPage(AuthService auth, ProductService svc, int productId, Action onBack)
        {
            _auth = auth; _svc = svc; _productId = productId; _onBack = onBack;
            BackColor = AppTheme.Background;
            Dock = DockStyle.Fill;
            Build();
        }

        private void Build()
        {
            _prices = _svc.GetPricesForProduct(_productId);
            if (_prices.Count == 0) { Controls.Add(new Label { Text = "Product not found.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }); return; }

            var first   = _prices.OrderBy(p => p.Price).First();
            var minPrice = _prices.Min(p => p.Price);
            var maxPrice = _prices.Max(p => p.Price);
            bool isFav   = _svc.IsFavorite(_auth.CurrentUser!.Id, _productId);

            // ── Outer scroll ──
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            // ── Back button ──
            var btnBack = new Button { Text = "← Back to Products", AutoSize = true, Height = 34, Location = new Point(0, 0) };
            AppTheme.StyleSecondaryButton(btnBack);
            btnBack.Click += (s, e) => _onBack();
            scroll.Controls.Add(btnBack);

            // ── Hero card ──
            var hero = new Panel {
                Location   = new Point(0, 50),
                Size       = new Size(900, 200),
                BackColor  = AppTheme.Surface,
                Anchor     = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            hero.Paint += (s, e) => {
                var g = e.Graphics;
                using var pen = new Pen(AppTheme.Border);
                g.DrawRectangle(pen, 0, 0, hero.Width - 1, hero.Height - 1);
            };

            // Emoji
            hero.Controls.Add(new Label {
                Text = first.ImageEmoji, Font = new Font("Segoe UI Emoji", 52f),
                Bounds = new Rectangle(18, 22, 110, 110),
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Category badge
            var catBadge = new Label {
                Text      = first.Category.ToUpper(),
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = AppTheme.Primary,
                BackColor = AppTheme.PrimaryLight,
                AutoSize  = false,
                Size      = new Size(120, 20),
                Location  = new Point(146, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            hero.Controls.Add(catBadge);

            // Brand
            hero.Controls.Add(new Label {
                Text = first.Brand, Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true,
                Location = new Point(146, 42)
            });

            // Product name
            hero.Controls.Add(new Label {
                Text = first.ProductName, Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary, AutoSize = false,
                Size = new Size(600, 50), Location = new Point(146, 58),
                MaximumSize = new Size(600, 60)
            });

            // Rating row
            var stars = BuildStars(first.Rating);
            stars.Location = new Point(146, 114);
            hero.Controls.Add(stars);

            hero.Controls.Add(new Label {
                Text = $"({first.ReviewCount:N0} reviews)  •  {_prices.Count} stores",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(210, 118)
            });

            // Price row
            hero.Controls.Add(new Label {
                Text = $"₹{minPrice:N0}",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = AppTheme.Primary, AutoSize = true, Location = new Point(146, 138)
            });

            if (first.OriginalPrice > minPrice)
            {
                var lblOrig = new Label {
                    Text = $"₹{first.OriginalPrice:N0}",
                    Font = new Font("Segoe UI", 11f),
                    ForeColor = AppTheme.TextMuted, AutoSize = true,
                    Location = new Point(245, 148)
                };
                lblOrig.Paint += (s, e) => {
                    var lbl = (Label)s!;
                    using var pen = new Pen(AppTheme.TextMuted, 1);
                    e.Graphics.DrawLine(pen, 0, lbl.Height / 2, lbl.Width, lbl.Height / 2);
                };
                hero.Controls.Add(lblOrig);

                hero.Controls.Add(new Label {
                    Text = $"{first.DiscountPct}% OFF",
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = Color.White, BackColor = AppTheme.Success,
                    AutoSize = false, Size = new Size(70, 22),
                    Location = new Point(330, 147), TextAlign = ContentAlignment.MiddleCenter
                });
            }

            // Favorite button (top right of hero)
            _btnFav = new Button {
                Text   = isFav ? "💔 Remove Favorite" : "❤ Add to Favorites",
                Size   = new Size(170, 34),
                Location = new Point(720, 18)
            };
            if (isFav) AppTheme.StyleDangerButton(_btnFav); else AppTheme.StyleSecondaryButton(_btnFav);
            _btnFav.Click += ToggleFav;
            hero.Controls.Add(_btnFav);

            scroll.Controls.Add(hero);

            // ── Description ──
            if (!string.IsNullOrWhiteSpace(first.Description))
            {
                var descPanel = new Panel { Location = new Point(0, 268), Size = new Size(900, 60), BackColor = AppTheme.Surface };
                descPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(AppTheme.Border), 0, 0, descPanel.Width-1, descPanel.Height-1);
                descPanel.Controls.Add(new Label {
                    Text = "ℹ  " + first.Description,
                    Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                    AutoSize = false, Size = new Size(870, 50), Location = new Point(14, 6),
                    MaximumSize = new Size(870, 60)
                });
                scroll.Controls.Add(descPanel);
            }

            // ── Price comparison table ──
            var lblComp = new Label {
                Text = "💸 Price Comparison Across Stores",
                Font = AppTheme.FontSubhead, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 344)
            };
            scroll.Controls.Add(lblComp);

            int tableY = 376;
            int rank = 0;
            foreach (var p in _prices.OrderBy(p => p.Price))
            {
                rank++;
                var row = BuildPriceRow(p, rank, minPrice, maxPrice);
                row.Location = new Point(0, tableY);
                scroll.Controls.Add(row);
                tableY += 82;
            }

            // ── Savings tip ──
            if (maxPrice - minPrice > 0)
            {
                var saving = maxPrice - minPrice;
                var tip = new Panel { Location = new Point(0, tableY + 10), Size = new Size(900, 46), BackColor = Color.FromArgb(236, 253, 245) };
                tip.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(AppTheme.Success), 0, 0, tip.Width-1, tip.Height-1);
                tip.Controls.Add(new Label {
                    Text = $"💡 You save up to ₹{saving:N0} by choosing the best-priced store!",
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = AppTheme.Success,
                    Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter
                });
                scroll.Controls.Add(tip);
            }

            Controls.Add(scroll);
        }

        private Panel BuildPriceRow(ProductPriceView p, int rank, decimal min, decimal max)
        {
            bool isBest = p.Price == min;
            var row = new Panel {
                Size      = new Size(900, 72),
                BackColor = isBest ? Color.FromArgb(236, 253, 245) : AppTheme.Surface,
                Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            row.Paint += (s, e) => {
                using var pen = new Pen(isBest ? AppTheme.Success : AppTheme.Border);
                if (isBest) { using var brush = new SolidBrush(Color.FromArgb(236, 253, 245)); e.Graphics.FillRectangle(brush, 0, 0, row.Width, row.Height); }
                e.Graphics.DrawRectangle(pen, 0, 0, row.Width - 1, row.Height - 1);
            };

            // Rank badge
            string rankIcon = rank switch { 1 => "🥇", 2 => "🥈", 3 => "🥉", _ => $"#{rank}" };
            row.Controls.Add(new Label {
                Text = rankIcon, Font = new Font("Segoe UI Emoji", 16f),
                Bounds = new Rectangle(10, 20, 44, 34), TextAlign = ContentAlignment.MiddleCenter
            });

            // Store name
            row.Controls.Add(new Label {
                Text = p.StoreName, Font = AppTheme.FontBold, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(62, 14)
            });

            // Stock
            var stockLbl = new Label {
                Text = p.StockDisplay,
                Font = AppTheme.FontSmall,
                ForeColor = p.InStock ? AppTheme.Success : AppTheme.Danger,
                AutoSize = true, Location = new Point(62, 36)
            };
            row.Controls.Add(stockLbl);

            // Rating mini
            row.Controls.Add(new Label {
                Text = $"⭐ {p.Rating:F1}",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(62, 52)
            });

            // Price bar
            decimal range = max - min;
            int barMaxW = 280;
            int barW    = range > 0 ? (int)((1 - (p.Price - min) / range) * barMaxW) + 30 : barMaxW;
            var barPanel = new Panel { Location = new Point(260, 24), Size = new Size(barMaxW, 14), BackColor = AppTheme.SurfaceDark };
            var barFill  = new Panel { Location = new Point(0, 0), Size = new Size(barW, 14), BackColor = isBest ? AppTheme.Success : AppTheme.Primary };
            barPanel.Controls.Add(barFill);
            row.Controls.Add(barPanel);

            // Price label
            row.Controls.Add(new Label {
                Text = p.PriceDisplay,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = isBest ? AppTheme.Success : AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(560, 22)
            });

            if (isBest)
                row.Controls.Add(new Label {
                    Text = "BEST PRICE", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    ForeColor = Color.White, BackColor = AppTheme.Success,
                    AutoSize = false, Size = new Size(70, 18), Location = new Point(560, 46),
                    TextAlign = ContentAlignment.MiddleCenter
                });

            // Open link button
            if (!string.IsNullOrWhiteSpace(p.ProductUrl))
            {
                var btnBuy = new Button { Text = "🛒 Buy Now", Size = new Size(100, 34), Location = new Point(786, 18) };
                AppTheme.StylePrimaryButton(btnBuy);
                btnBuy.BackColor = isBest ? AppTheme.Success : AppTheme.Primary;
                string url = p.ProductUrl;
                btnBuy.Click += (s, e) => {
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); }
                    catch { MessageBox.Show("Could not open: " + url); }
                };
                row.Controls.Add(btnBuy);
            }

            return row;
        }

        private static Panel BuildStars(double rating)
        {
            var p = new Panel { Size = new Size(90, 22), BackColor = Color.Transparent };
            for (int i = 0; i < 5; i++)
            {
                var star = new Label {
                    Text = i < (int)Math.Round(rating) ? "★" : "☆",
                    Font = new Font("Segoe UI", 11f),
                    ForeColor = Color.FromArgb(245, 158, 11),
                    AutoSize = true, Location = new Point(i * 16, 0)
                };
                p.Controls.Add(star);
            }
            return p;
        }

        private void ToggleFav(object? sender, EventArgs e)
        {
            string msg = _svc.ToggleFavorite(_auth.CurrentUser!.Id, _productId);
            bool isFav = _svc.IsFavorite(_auth.CurrentUser!.Id, _productId);
            _btnFav.Text = isFav ? "💔 Remove Favorite" : "❤ Add to Favorites";
            if (isFav) AppTheme.StyleDangerButton(_btnFav); else AppTheme.StyleSecondaryButton(_btnFav);
            MessageBox.Show(msg, "Favorites", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
