using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class RecentlyViewedPage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;
        private DataGridView _grid = null!;
        private Label        _lbl  = null!;
        private List<ProductPriceView> _data = new();

        public RecentlyViewedPage(AuthService auth, ProductService svc)
        {
            _auth = auth; _svc = svc;
            BackColor = AppTheme.Background;
            Build();
            Load();
        }

        private void Build()
        {
            Controls.Add(new Label { Text = "🕐  Recently Viewed",
                Font = AppTheme.FontHeading, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 0) });

            _lbl = new Label { Text = "", Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(0, 34) };
            Controls.Add(_lbl);

            var bRef = new Button { Text = "↻  Refresh", Location = new Point(0, 60), Size = new Size(110, 34) };
            AppTheme.StyleSecondaryButton(bRef); bRef.Click += (s, e) => Load();
            Controls.Add(bRef);

            var bFav = new Button { Text = "❤  Favourite", Location = new Point(122, 60), Size = new Size(118, 34) };
            AppTheme.StylePrimaryButton(bFav); bFav.Click += ToggleFav;
            Controls.Add(bFav);

            _grid = new DataGridView();
            AppTheme.StyleGrid(_grid);
            _grid.Bounds = new Rectangle(0, 108, 820, 500);
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            Controls.Add(_grid);
        }

        private void Load()
        {
            _data = _svc.GetRecentlyViewed(_auth.CurrentUser!.Id);
            _lbl.Text = $"Showing {_data.Count} recently viewed product(s).";
            _grid.DataSource = _data.Select(p => new {
                p.ProductId, Product = p.ProductName, Category = p.Category,
                BestPrice = p.PriceDisplay, Store = p.StoreName,
                Rating = p.RatingDisplay, Availability = p.StockDisplay
            }).ToList();
            if (_grid.Columns.Count > 0)
            {
                _grid.Columns["ProductId"]!.Visible  = false;
                _grid.Columns["Product"]!.FillWeight = 240;
            }
        }

        private void ToggleFav(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            int pid = (int)(_grid.SelectedRows[0].Cells["ProductId"]?.Value ?? -1);
            if (pid < 0) return;
            string msg = _svc.ToggleFavorite(_auth.CurrentUser!.Id, pid);
            MessageBox.Show(msg, "Favourites", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
