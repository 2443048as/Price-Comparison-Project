using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class SearchPage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;

        private TextBox      _tbSearch  = null!;
        private ComboBox     _cbCat     = null!, _cbSort = null!;
        private DataGridView _dgList    = null!, _dgPrices = null!;
        private Label        _lblStatus = null!, _lblName = null!, _lblRating = null!;
        private Button       _btnFav    = null!, _btnLink = null!;
        private SplitContainer _split   = null!;
        private List<ProductPriceView> _all   = new();
        private int          _selId     = -1;

        public SearchPage(AuthService auth, ProductService svc)
        {
            _auth = auth; _svc = svc;
            BackColor = AppTheme.Background;
            Build();
            LoadCats();
            DoSearch();
        }

        private void Build()
        {
            // ── Header + search bar (Top) ──────────────────────────────────
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.Transparent };

            topPanel.Controls.Add(new Label { Text = "Search Products",
                Font = AppTheme.FontHeading, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 0) });

            _tbSearch = new TextBox { PlaceholderText = "Search by name or category…",
                Location = new Point(0, 34), Size = new Size(340, 30) };
            AppTheme.StyleInput(_tbSearch);
            _tbSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoSearch(); };
            topPanel.Controls.Add(_tbSearch);

            _cbCat = new ComboBox { Location = new Point(352, 34), Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            topPanel.Controls.Add(_cbCat);

            _cbSort = new ComboBox { Location = new Point(514, 34), Size = new Size(170, 30),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = AppTheme.FontBody };
            _cbSort.Items.AddRange(new object[] {
                "Sort: Lowest Price","Sort: Highest Price","Sort: Highest Rating","Sort: Store Name" });
            _cbSort.SelectedIndex = 0;
            topPanel.Controls.Add(_cbSort);

            var btnSrch = new Button { Text = "🔍  Search", Location = new Point(696, 32), Size = new Size(110, 34) };
            AppTheme.StylePrimaryButton(btnSrch);
            btnSrch.Click += (s, e) => DoSearch();
            topPanel.Controls.Add(btnSrch);

            var btnClr = new Button { Text = "✕ Clear", Location = new Point(818, 32), Size = new Size(80, 34) };
            AppTheme.StyleSecondaryButton(btnClr);
            btnClr.Click += (s, e) => { _tbSearch.Clear(); _cbCat.SelectedIndex = 0; DoSearch(); };
            topPanel.Controls.Add(btnClr);

            // ── Status label (Top) ─────────────────────────────────────────
            _lblStatus = new Label { Text = "Loading…", Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary, Dock = DockStyle.Top, Height = 22 };

            // ── Split (Fill) ───────────────────────────────────────────────
            _split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal,
                SplitterDistance = 310, Panel1MinSize = 180, Panel2MinSize = 140,
                BackColor = AppTheme.Background };

            // Top half — product list
            _dgList = new DataGridView();
            AppTheme.StyleGrid(_dgList);
            _dgList.Dock = DockStyle.Fill;
            _dgList.SelectionChanged += OnSelect;
            _dgList.CellDoubleClick  += (s, e) => OpenLink();
            _split.Panel1.Controls.Add(_dgList);

            // Bottom half — price detail
            var detail = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Surface,
                                     Padding = new Padding(14) };
            detail.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppTheme.Border),
                                          0, 0, detail.Width, 0);

            detail.Controls.Add(new Label { Text = "Price Comparison",
                Font = AppTheme.FontSubhead, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(14, 8) });

            _lblName = new Label { Text = "Select a product above to compare prices",
                Font = AppTheme.FontBold, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(14, 32) };
            detail.Controls.Add(_lblName);

            _lblRating = new Label { Text = "", Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(14, 54) };
            detail.Controls.Add(_lblRating);

            _btnFav = new Button { Text = "❤  Add to Favorites",
                Location = new Point(14, 76), Size = new Size(170, 34), Visible = false };
            AppTheme.StyleSecondaryButton(_btnFav);
            _btnFav.Click += ToggleFav;
            detail.Controls.Add(_btnFav);

            _btnLink = new Button { Text = "🔗  Open Store Link",
                Location = new Point(196, 76), Size = new Size(160, 34), Visible = false };
            AppTheme.StylePrimaryButton(_btnLink);
            _btnLink.Click += (s, e) => OpenLink();
            detail.Controls.Add(_btnLink);

            _dgPrices = new DataGridView();
            AppTheme.StyleGrid(_dgPrices);
            _dgPrices.Location = new Point(14, 122);
            _dgPrices.Size     = new Size(800, 120);
            _dgPrices.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            detail.Controls.Add(_dgPrices);
            _split.Panel2.Controls.Add(detail);

            // Stack in correct order: split fills, then status on top, then topPanel on very top
            Controls.Add(_split);
            Controls.Add(_lblStatus);
            Controls.Add(topPanel);
        }

        private void LoadCats()
        {
            _cbCat.Items.Clear();
            foreach (var c in _svc.GetCategories()) _cbCat.Items.Add(c);
            _cbCat.SelectedIndex = 0;
        }

        private void DoSearch()
        {
            string q    = _tbSearch.Text.Trim();
            string cat  = _cbCat.SelectedItem?.ToString() ?? "All Categories";
            string sort = _cbSort.SelectedIndex switch
            { 1 => "priceDesc", 2 => "rating", 3 => "store", _ => "price" };

            _all = _svc.Search(q, sort, cat);
            var grouped = _all.GroupBy(x => x.ProductId)
                              .Select(g => g.OrderBy(x => x.Price).First()).ToList();

            _dgList.DataSource = grouped.Select(p => new {
                p.ProductId,
                Product      = p.ProductName,
                Category     = p.Category,
                BestPrice    = p.PriceDisplay,
                BestStore    = p.StoreName,
                Rating       = p.RatingDisplay,
                Availability = p.StockDisplay,
                Stores       = _all.Count(x => x.ProductId == p.ProductId)
            }).ToList();

            if (_dgList.Columns.Count > 0)
            {
                _dgList.Columns["ProductId"]!.Visible     = false;
                _dgList.Columns["Product"]!.FillWeight    = 220;
                _dgList.Columns["BestPrice"]!.FillWeight  = 80;
                _dgList.Columns["Rating"]!.FillWeight     = 110;
            }

            _lblStatus.Text  = $"{grouped.Count} product(s) found — {_all.Count} price entries.";
            _selId           = -1;
            _dgPrices.DataSource = null;
            _lblName.Text        = "Select a product above to compare prices";
            _lblRating.Text      = "";
            _btnFav.Visible      = false;
            _btnLink.Visible     = false;
        }

        private void OnSelect(object? sender, EventArgs e)
        {
            if (_dgList.SelectedRows.Count == 0) return;
            _selId = (int)(_dgList.SelectedRows[0].Cells["ProductId"]?.Value ?? -1);
            if (_selId < 0) return;

            _svc.TrackView(_auth.CurrentUser!.Id, _selId);

            var prices = _all.Where(x => x.ProductId == _selId).OrderBy(x => x.Price).ToList();
            var first  = prices.FirstOrDefault();
            if (first == null) return;

            _lblName.Text   = first.ProductName;
            _lblRating.Text = $"⭐ {first.Rating:F1}  ({first.ReviewCount:N0} reviews)  •  {first.Category}";

            bool isFav      = _svc.IsFavorite(_auth.CurrentUser!.Id, _selId);
            _btnFav.Text    = isFav ? "💔  Remove Favorite" : "❤  Add to Favorites";
            _btnFav.Visible = true;
            _btnLink.Visible = prices.Any(p => !string.IsNullOrWhiteSpace(p.ProductUrl));

            _dgPrices.DataSource = prices.Select((p, i) => new
            {
                Rank  = i == 0 ? "🥇 Best" : (i == 1 ? "🥈" : (i == 2 ? "🥉" : $"#{i+1}")),
                Store = p.StoreName, Price = p.PriceDisplay,
                Availability = p.StockDisplay,
                Link  = string.IsNullOrWhiteSpace(p.ProductUrl) ? "—" : "Click to open",
                PriceId = p.PriceId, Url = p.ProductUrl
            }).ToList();

            if (_dgPrices.Columns.Count > 0)
            {
                _dgPrices.Columns["PriceId"]!.Visible = false;
                _dgPrices.Columns["Url"]!.Visible     = false;
                _dgPrices.Columns["Rank"]!.FillWeight = 60;
                _dgPrices.Columns["Price"]!.FillWeight = 80;
            }
        }

        private void ToggleFav(object? sender, EventArgs e)
        {
            if (_selId < 0) return;
            string msg = _svc.ToggleFavorite(_auth.CurrentUser!.Id, _selId);
            bool isFav = _svc.IsFavorite(_auth.CurrentUser!.Id, _selId);
            _btnFav.Text    = isFav ? "💔  Remove Favorite" : "❤  Add to Favorites";
            _lblStatus.Text = msg;
        }

        private void OpenLink()
        {
            if (_dgPrices.SelectedRows.Count == 0) return;
            string url = _dgPrices.SelectedRows[0].Cells["Url"]?.Value?.ToString() ?? "";
            if (url.StartsWith("http"))
            {
                try { System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); }
                catch { MessageBox.Show("Could not open link: " + url); }
            }
        }
    }
}
