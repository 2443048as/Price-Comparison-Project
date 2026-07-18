using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class MainForm : Form
    {
        private readonly AuthService    _auth;
        private readonly ProductService _svc = new();

        private Panel        _content = null!;
        private Button       _btnDash = null!, _btnBrowse = null!,
                             _btnFav  = null!, _btnRecent = null!,
                             _btnAdmin = null!;
        private UserControl? _currentPage;

        public MainForm(AuthService auth)
        {
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            Build();
            GoTo(MakeDashboard(), _btnDash);
        }

        private void Build()
        {
            string user = _auth.CurrentUser?.Username ?? "User";
            Text = $"PriceComp — {user}";
            Size = new Size(1300, 820); MinimumSize = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.Background; Font = AppTheme.FontBody;

            // ── Top bar ──
            var top = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = AppTheme.Surface };
            top.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppTheme.Border), 0, top.Height-1, top.Width, top.Height-1);
            top.Controls.Add(new Label { Text = "💰 PriceComp",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = AppTheme.Primary,
                AutoSize = true, Location = new Point(AppTheme.SidebarWidth + 18, 12) });
            top.Controls.Add(new Label {
                Text = $"👤  {user}" + (_auth.IsAdmin ? "  ✦ Admin" : ""),
                Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 18, 0) });

            // ── Sidebar ──
            var side = new Panel { Dock = DockStyle.Left, Width = AppTheme.SidebarWidth, BackColor = AppTheme.Sidebar };

            string av = (user.Length > 0 ? user[0].ToString() : "U").ToUpper();
            var avPanel = new Panel { Height = 76, Dock = DockStyle.Top, BackColor = AppTheme.SidebarHover };
            avPanel.Controls.Add(new Label { Text = av,
                Font = new Font("Segoe UI", 19f, FontStyle.Bold), ForeColor = Color.White,
                BackColor = AppTheme.Primary, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(42, 42), Location = new Point(14, 17) });
            avPanel.Controls.Add(new Label { Text = user, Font = AppTheme.FontNavBold, ForeColor = AppTheme.SidebarText, AutoSize = true, Location = new Point(64, 20) });
            avPanel.Controls.Add(new Label { Text = _auth.IsAdmin ? "Administrator" : "Member",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted, AutoSize = true, Location = new Point(64, 40) });
            side.Controls.Add(avPanel);

            SideLabel(side, "NAVIGATION", 92);
            _btnDash   = NavBtn(side, "🏠  Dashboard",       138, () => GoTo(MakeDashboard(), _btnDash));
            _btnBrowse = NavBtn(side, "🛍  Browse Products", 182, () => GoToBrowse());
            _btnFav    = NavBtn(side, "❤  Favorites",        226, () => GoTo(new FavoritesPage(_auth, _svc), _btnFav));
            _btnRecent = NavBtn(side, "🕐  Recently Viewed", 270, () => GoTo(new RecentlyViewedPage(_auth, _svc), _btnRecent));

            if (_auth.IsAdmin)
            {
                SideLabel(side, "ADMIN", 318);
                _btnAdmin = NavBtn(side, "⚙  Manage Products", 352, () => GoTo(new AdminPage(_svc), _btnAdmin));
            }

            var btnOut = new Button { Text = "⏻  Sign Out",
                Dock = DockStyle.Bottom, Height = 46,
                BackColor = AppTheme.Sidebar, ForeColor = AppTheme.TextMuted,
                FlatStyle = FlatStyle.Flat, Font = AppTheme.FontNav,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18,0,0,0), Cursor = Cursors.Hand };
            btnOut.FlatAppearance.BorderSize = 0;
            btnOut.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            btnOut.Click += (s, e) => DoLogout();
            side.Controls.Add(btnOut);

            // ── Content ──
            _content = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background, Padding = new Padding(22) };

            Controls.Add(_content);
            Controls.Add(side);
            Controls.Add(top);
        }

        public void GoTo(UserControl page, Button? active)
        {
            foreach (var b in new[] { _btnDash, _btnBrowse, _btnFav, _btnRecent, _btnAdmin })
            {
                if (b == null) continue;
                b.BackColor = AppTheme.Sidebar; b.ForeColor = AppTheme.SidebarText; b.Font = AppTheme.FontNav;
            }
            if (active != null) { active.BackColor = AppTheme.SidebarActive; active.ForeColor = Color.White; active.Font = AppTheme.FontNavBold; }
            _currentPage?.Dispose();
            _content.Controls.Clear();
            _currentPage = page;
            page.Dock = DockStyle.Fill;
            _content.Controls.Add(page);
        }

        public void GoToBrowse()
        {
            GoTo(new BrowsePage(_auth, _svc, this), _btnBrowse);
        }

        public void GoToBrowseCategory(string cat)
        {
            // Navigate to browse and pre-filter — simple approach: just go to browse
            GoTo(new BrowsePage(_auth, _svc, this), _btnBrowse);
        }

        public void GoToDetail(ProductDetailPage detail)
        {
            // No sidebar highlight for detail — keep browse active
            _currentPage?.Dispose();
            _content.Controls.Clear();
            _currentPage = detail;
            detail.Dock = DockStyle.Fill;
            _content.Controls.Add(detail);
        }

        private UserControl MakeDashboard() => new DashboardPage(_auth, _svc, this);

        private void DoLogout()
        {
            if (MessageBox.Show("Sign out?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _auth.Logout();
            var login = new LoginForm(_auth);
            login.FormClosed += (s, e) => Application.Exit();
            login.Show();
            Close();
        }

        private static void SideLabel(Panel side, string text, int y) =>
            side.Controls.Add(new Label { Text = text,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = AppTheme.TextMuted,
                AutoSize = false, Bounds = new Rectangle(14, y, AppTheme.SidebarWidth-14, 18),
                TextAlign = ContentAlignment.MiddleLeft });

        private static Button NavBtn(Panel side, string text, int y, Action onClick)
        {
            var b = new Button { Text = text,
                Bounds = new Rectangle(0, y, AppTheme.SidebarWidth, AppTheme.NavItemHeight),
                BackColor = AppTheme.Sidebar, ForeColor = AppTheme.SidebarText,
                FlatStyle = FlatStyle.Flat, Font = AppTheme.FontNav,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18,0,0,0), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            b.Click += (s, e) => onClick();
            side.Controls.Add(b);
            return b;
        }
    }
}
