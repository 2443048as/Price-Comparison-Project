using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class AdminPage : UserControl
    {
        private readonly ProductService _svc;
        private DataGridView _dgProd = null!, _dgPrices = null!;
        private Label        _lblSt  = null!;
        private int          _selId  = -1;

        public AdminPage(ProductService svc)
        {
            _svc = svc;
            BackColor = AppTheme.Background;
            Build();
            LoadAll();
        }

        private void Build()
        {
            Controls.Add(new Label { Text = "⚙  Product Management",
                Font = AppTheme.FontHeading, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 0) });
            Controls.Add(new Label { Text = "⚠  Admin Mode — changes are saved to the SQLite database.",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.Warning,
                AutoSize = true, Location = new Point(0, 34) });

            var bRef = MkBtn("↻  Refresh", 0,   false); bRef.Click += (s,e) => LoadAll();
            var bDel = MkBtn("🗑  Delete",  114, true);  bDel.Click += Del;
            var bUpd = MkBtn("✏  Update Price", 228, false); bUpd.Click += UpdPrice;

            _lblSt = new Label { Text = "", Font = AppTheme.FontSmall,
                ForeColor = AppTheme.Success, AutoSize = true, Location = new Point(0, 100) };
            Controls.Add(_lblSt);

            Controls.Add(new Label { Text = "All Products", Font = AppTheme.FontSubhead,
                ForeColor = AppTheme.TextPrimary, AutoSize = true, Location = new Point(0, 122) });

            _dgProd = new DataGridView();
            AppTheme.StyleGrid(_dgProd);
            _dgProd.Bounds = new Rectangle(0, 148, 860, 220);
            _dgProd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _dgProd.SelectionChanged += OnProdSel;
            Controls.Add(_dgProd);

            Controls.Add(new Label { Text = "Prices for Selected Product",
                Font = AppTheme.FontSubhead, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 382) });

            _dgPrices = new DataGridView();
            AppTheme.StyleGrid(_dgPrices);
            _dgPrices.Bounds = new Rectangle(0, 408, 860, 200);
            _dgPrices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(_dgPrices);
        }

        private Button MkBtn(string text, int x, bool danger)
        {
            var b = new Button { Text = text, Location = new Point(x, 62), Size = new Size(110, 34) };
            if (danger) AppTheme.StyleDangerButton(b); else AppTheme.StyleSecondaryButton(b);
            Controls.Add(b); return b;
        }

        private List<ProductPriceView> _all = new();

        private void LoadAll()
        {
            _all = _svc.Search("", "price");
            _dgProd.DataSource = _all.GroupBy(x => x.ProductId).Select(g => new {
                ProductId   = g.Key,
                Product     = g.First().ProductName,
                Category    = g.First().Category,
                LowestPrice = $"₹{g.Min(x => x.Price):N0}",
                Rating      = g.First().Rating,
                Stores      = g.Count()
            }).ToList();
            if (_dgProd.Columns.Count > 0)
            {
                _dgProd.Columns["ProductId"]!.Visible  = false;
                _dgProd.Columns["Product"]!.FillWeight = 260;
            }
            _dgPrices.DataSource = null;
            _selId = -1;
        }

        private void OnProdSel(object? sender, EventArgs e)
        {
            if (_dgProd.SelectedRows.Count == 0) return;
            _selId = (int)(_dgProd.SelectedRows[0].Cells["ProductId"]?.Value ?? -1);
            if (_selId < 0) return;
            _dgPrices.DataSource = _all.Where(x => x.ProductId == _selId).OrderBy(x => x.Price)
                .Select(p => new { p.PriceId, Store = p.StoreName,
                    Price = p.PriceDisplay, InStock = p.StockDisplay, URL = p.ProductUrl }).ToList();
            if (_dgPrices.Columns.Count > 0) _dgPrices.Columns["PriceId"]!.Visible = false;
        }

        private void Del(object? sender, EventArgs e)
        {
            if (_selId < 0) { MessageBox.Show("Select a product first."); return; }
            string name = _dgProd.SelectedRows[0].Cells["Product"]?.Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete '{name}'?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DatabaseService.DeleteProduct(_selId);
            _lblSt.Text = "✓ Deleted."; _lblSt.ForeColor = AppTheme.Success;
            LoadAll();
        }

        private void UpdPrice(object? sender, EventArgs e)
        {
            if (_dgPrices.SelectedRows.Count == 0) { MessageBox.Show("Select a price row first."); return; }
            int pid = (int)(_dgPrices.SelectedRows[0].Cells["PriceId"]?.Value ?? -1);
            if (pid < 0) return;
            string store = _dgPrices.SelectedRows[0].Cells["Store"]?.Value?.ToString() ?? "";
            string? inp  = InputDialog($"New price (INR) for {store}:", "Update Price");
            if (string.IsNullOrWhiteSpace(inp)) return;
            if (!decimal.TryParse(inp, out decimal newP) || newP <= 0)
            { MessageBox.Show("Enter a valid positive number."); return; }

            // Update price in SQL Server LocalDB
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseService.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Prices SET Price=@p WHERE Id=@id;";
            cmd.Parameters.AddWithValue("@p", newP);
            cmd.Parameters.AddWithValue("@id", pid);
            cmd.ExecuteNonQuery();
            _lblSt.Text = "✓ Price updated."; _lblSt.ForeColor = AppTheme.Success;
            LoadAll(); OnProdSel(null, EventArgs.Empty);
        }

        private static string? InputDialog(string prompt, string title)
        {
            using var f = new Form { Text = title, Size = new Size(360, 148),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, BackColor = AppTheme.Background };
            var lbl = new Label { Text = prompt, AutoSize = true, Location = new Point(14, 14),
                Font = AppTheme.FontBody, ForeColor = AppTheme.TextPrimary };
            var tb  = new TextBox { Location = new Point(14, 42), Size = new Size(318, 28), Font = AppTheme.FontBody };
            AppTheme.StyleInput(tb);
            var bOk = new Button { Text = "OK", Bounds = new Rectangle(154, 78, 88, 32),
                DialogResult = DialogResult.OK };
            AppTheme.StylePrimaryButton(bOk);
            var bCx = new Button { Text = "Cancel", Bounds = new Rectangle(252, 78, 80, 32),
                DialogResult = DialogResult.Cancel };
            AppTheme.StyleSecondaryButton(bCx);
            f.Controls.AddRange(new Control[] { lbl, tb, bOk, bCx });
            f.AcceptButton = bOk; f.CancelButton = bCx; tb.Focus();
            return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }
    }
}
