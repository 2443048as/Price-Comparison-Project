using PriceComparison.Core.Models;
using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class FavoritesPage : UserControl
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc;

        private DataGridView _grid    = null!;
        private Label        _lblCnt  = null!;
        private Panel        _detail  = null!;
        private Label        _lblTitle2 = null!;
        private TextBox      _tbLabel   = null!;
        private RichTextBox  _rtbNote   = null!;
        private DateTimePicker _dtpDate = null!, _dtpTime = null!;
        private CheckBox     _chkRem  = null!;
        private Label        _lblCdwn = null!;
        private System.Windows.Forms.Timer _timer = null!;

        private ProductPriceView?          _sel  = null;
        private List<ProductPriceView>     _data = new();
        private const string NotePH = "Type a note — price history, why you want it…";

        public FavoritesPage(AuthService auth, ProductService svc)
        {
            _auth = auth; _svc = svc;
            BackColor = AppTheme.Background;
            Build();
            Load();
        }

        private void Build()
        {
            // Header
            Controls.Add(new Label { Text = "❤  Favourite Products",
                Font = AppTheme.FontHeading, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(0, 0) });

            _lblCnt = new Label { Text = "", Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(0, 34) };
            Controls.Add(_lblCnt);

            // Action buttons
            var bRef = Btn("↻  Refresh",    0,   false); bRef.Click += (s,e) => Load();
            var bRem = Btn("💔  Remove",    124, true);  bRem.Click += RemoveFav;
            var bLnk = Btn("🔗  Open Link", 248, false); bLnk.Click += OpenLink;

            // Grid
            _grid = new DataGridView();
            AppTheme.StyleGrid(_grid);
            _grid.Bounds = new Rectangle(0, 108, 820, 198);
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _grid.SelectionChanged += OnSel;
            Controls.Add(_grid);

            // Detail / note panel
            _detail = new Panel { Bounds = new Rectangle(0, 322, 820, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = AppTheme.Surface };
            _detail.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(AppTheme.Border),
                                            0, 0, _detail.Width-1, _detail.Height-1);

            _lblTitle2 = new Label { Text = "📝  Select a favourite above to edit details",
                Font = AppTheme.FontSubhead, ForeColor = AppTheme.TextPrimary,
                AutoSize = false, Bounds = new Rectangle(14, 10, 780, 26) };
            _detail.Controls.Add(_lblTitle2);

            // Label field
            _detail.Controls.Add(new Label { Text = "Custom Label:",
                Font = AppTheme.FontBold, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(14, 46) });
            _tbLabel = new TextBox { Location = new Point(126, 43), Size = new Size(290, 28),
                PlaceholderText = "e.g. Birthday gift, Price watching…" };
            AppTheme.StyleInput(_tbLabel);
            _detail.Controls.Add(_tbLabel);

            // Note
            _detail.Controls.Add(new Label { Text = "Personal Note:",
                Font = AppTheme.FontBold, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(14, 80) });
            _rtbNote = new RichTextBox { Bounds = new Rectangle(14, 100, 784, 78),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = AppTheme.FontBody, BackColor = AppTheme.SurfaceDark,
                ForeColor = AppTheme.TextMuted, BorderStyle = BorderStyle.FixedSingle,
                Text = NotePH, Tag = NotePH };
            _rtbNote.Enter += (s, e) => { if (_rtbNote.Text == NotePH) { _rtbNote.Text = ""; _rtbNote.ForeColor = AppTheme.TextPrimary; } };
            _rtbNote.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(_rtbNote.Text)) { _rtbNote.Text = NotePH; _rtbNote.ForeColor = AppTheme.TextMuted; } };
            _detail.Controls.Add(_rtbNote);

            // Reminder
            _chkRem = new CheckBox { Text = "Set Reminder:", Font = AppTheme.FontBold,
                ForeColor = AppTheme.TextSecondary, AutoSize = true,
                Location = new Point(14, 192), Cursor = Cursors.Hand };
            _chkRem.CheckedChanged += (s, e) => { _dtpDate.Enabled = _dtpTime.Enabled = _chkRem.Checked; UpdateCdwn(); };
            _detail.Controls.Add(_chkRem);

            _dtpDate = new DateTimePicker { Location = new Point(124, 188), Size = new Size(150, 28),
                Font = AppTheme.FontBody, Format = DateTimePickerFormat.Short,
                Enabled = false, MinDate = DateTime.Today };
            _dtpDate.ValueChanged += (s, e) => UpdateCdwn();
            _detail.Controls.Add(_dtpDate);

            _detail.Controls.Add(new Label { Text = "at", Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary, AutoSize = true, Location = new Point(284, 194) });

            _dtpTime = new DateTimePicker { Location = new Point(306, 188), Size = new Size(94, 28),
                Font = AppTheme.FontBody, Format = DateTimePickerFormat.Time,
                ShowUpDown = true, Enabled = false };
            _dtpTime.ValueChanged += (s, e) => UpdateCdwn();
            _detail.Controls.Add(_dtpTime);

            _lblCdwn = new Label { Text = "", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = AppTheme.Primary, AutoSize = true, Location = new Point(414, 192) };
            _detail.Controls.Add(_lblCdwn);

            // Buttons
            var bSave = new Button { Text = "💾  Save Details", Bounds = new Rectangle(14, 240, 178, 36) };
            AppTheme.StylePrimaryButton(bSave); bSave.Click += Save;
            _detail.Controls.Add(bSave);

            var bClr = new Button { Text = "✕ Clear", Bounds = new Rectangle(204, 240, 86, 36) };
            AppTheme.StyleSecondaryButton(bClr);
            bClr.Click += (s, e) => { _tbLabel.Clear(); _rtbNote.Clear(); _chkRem.Checked = false; _lblCdwn.Text = ""; };
            _detail.Controls.Add(bClr);

            Controls.Add(_detail);

            // Countdown timer (1 min tick)
            _timer = new System.Windows.Forms.Timer { Interval = 60000 };
            _timer.Tick += (s, e) => UpdateCdwn();
            _timer.Start();
        }

        private Button Btn(string text, int x, bool danger)
        {
            var b = new Button { Text = text, Location = new Point(x, 60), Size = new Size(112, 34) };
            if (danger) AppTheme.StyleDangerButton(b); else AppTheme.StyleSecondaryButton(b);
            Controls.Add(b);
            return b;
        }

        private void Load()
        {
            _data = _svc.GetFavorites(_auth.CurrentUser!.Id);
            _lblCnt.Text = $"You have {_data.Count} favourite product(s).";

            _grid.DataSource = _data.Select(p => new
            {
                p.ProductId, p.ProductUrl,
                Label     = string.IsNullOrWhiteSpace(p.LabelName) ? "—" : "🏷 " + p.LabelName,
                Product   = p.ProductName, Category = p.Category,
                BestPrice = p.PriceDisplay, Store    = p.StoreName, Rating = p.RatingDisplay,
                Note      = string.IsNullOrWhiteSpace(p.Note) ? "—" : "✏ " + Trunc(p.Note, 28),
                Reminder  = string.IsNullOrWhiteSpace(p.ReminderDate) ? "—"
                             : "🔔 " + p.ReminderDate + (string.IsNullOrWhiteSpace(p.ReminderTime) ? "" : " " + p.ReminderTime)
            }).ToList();

            if (_grid.Columns.Count > 0)
            {
                _grid.Columns["ProductId"]!.Visible  = false;
                _grid.Columns["ProductUrl"]!.Visible = false;
                _grid.Columns["Product"]!.FillWeight  = 200;
                _grid.Columns["Label"]!.FillWeight    = 100;
                _grid.Columns["Note"]!.FillWeight     = 130;
            }

            _sel = null;
            _lblTitle2.Text = "📝  Select a favourite above to edit details";
            _tbLabel.Clear(); _rtbNote.Text = NotePH; _rtbNote.ForeColor = AppTheme.TextMuted;
            _chkRem.Checked = false; _lblCdwn.Text = "";
        }

        private void OnSel(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            int pid = (int)(_grid.SelectedRows[0].Cells["ProductId"]?.Value ?? -1);
            if (pid < 0) return;
            _sel = _data.FirstOrDefault(x => x.ProductId == pid);
            if (_sel == null) return;

            _lblTitle2.Text = $"📝  {_sel.ProductName}";
            _tbLabel.Text   = _sel.LabelName ?? "";

            if (string.IsNullOrWhiteSpace(_sel.Note))
            { _rtbNote.Text = NotePH; _rtbNote.ForeColor = AppTheme.TextMuted; }
            else
            { _rtbNote.Text = _sel.Note; _rtbNote.ForeColor = AppTheme.TextPrimary; }

            if (!string.IsNullOrWhiteSpace(_sel.ReminderDate) &&
                DateTime.TryParse(_sel.ReminderDate, out var dt))
            {
                _chkRem.Checked = true; _dtpDate.Enabled = true; _dtpTime.Enabled = true;
                _dtpDate.Value  = dt < DateTime.Today ? DateTime.Today : dt;
            }
            else { _chkRem.Checked = false; _dtpDate.Enabled = false; _dtpTime.Enabled = false; }

            if (!string.IsNullOrWhiteSpace(_sel.ReminderTime) &&
                TimeSpan.TryParse(_sel.ReminderTime, out var ts))
                _dtpTime.Value = DateTime.Today.Add(ts);
            else
                _dtpTime.Value = DateTime.Today.AddHours(9);

            UpdateCdwn();
        }

        private void UpdateCdwn()
        {
            if (!_chkRem.Checked) { _lblCdwn.Text = ""; return; }
            int days = (_dtpDate.Value.Date - DateTime.Today).Days;
            if      (days <  0) { _lblCdwn.Text = "⚠ Passed!";                        _lblCdwn.ForeColor = AppTheme.Danger; }
            else if (days == 0) { _lblCdwn.Text = $"🔔 TODAY at {_dtpTime.Value:HH:mm}!"; _lblCdwn.ForeColor = AppTheme.Accent; }
            else if (days == 1) { _lblCdwn.Text = "🔔 Tomorrow!";                     _lblCdwn.ForeColor = AppTheme.Warning; }
            else                { _lblCdwn.Text = $"⏳ {days} days";                  _lblCdwn.ForeColor = AppTheme.Primary; }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (_sel == null) { MessageBox.Show("Select a favourite first.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            string note  = _rtbNote.ForeColor == AppTheme.TextMuted ? "" : _rtbNote.Text.Trim();
            string label = _tbLabel.Text.Trim();
            string date  = _chkRem.Checked ? _dtpDate.Value.ToString("yyyy-MM-dd") : "";
            string time  = _chkRem.Checked ? _dtpTime.Value.ToString("HH:mm") : "";

            _svc.SaveFavoriteDetails(_auth.CurrentUser!.Id, _sel.ProductId, note, date, label, time);

            _lblCnt.Text = "✓ Saved!";
            Load();
            Task.Delay(1800).ContinueWith(_ =>
            {
                try { if (!IsDisposed) Invoke(() => _lblCnt.Text = $"You have {_data.Count} favourite product(s)."); }
                catch { }
            });
        }

        private void RemoveFav(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            int pid = (int)(_grid.SelectedRows[0].Cells["ProductId"]?.Value ?? -1);
            if (pid < 0) return;
            _svc.ToggleFavorite(_auth.CurrentUser!.Id, pid);
            Load();
        }

        private void OpenLink(object? sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            string url = _grid.SelectedRows[0].Cells["ProductUrl"]?.Value?.ToString() ?? "";
            if (url.StartsWith("http"))
                try { System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true }); }
                catch { MessageBox.Show("Could not open link."); }
        }

        protected override void Dispose(bool disposing)
        { if (disposing) _timer?.Dispose(); base.Dispose(disposing); }

        private static string Trunc(string s, int max) => s.Length <= max ? s : s[..max] + "…";
    }
}
