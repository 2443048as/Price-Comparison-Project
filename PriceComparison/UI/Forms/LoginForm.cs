using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthService _auth;
        private TextBox  _tbUser  = null!;
        private TextBox  _tbPass  = null!;
        private Label    _lblErr  = null!;
        private Button   _btnLogin = null!;

        public LoginForm(AuthService auth)
        {
            _auth = auth;
            Build();
        }

        private void Build()
        {
            Text            = "PriceComp — Sign In";
            Size            = new Size(900, 600);
            MinimumSize     = new Size(800, 520);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor       = AppTheme.Background;
            Font            = AppTheme.FontBody;

            // ── Left panel ────────────────────────────────────────────────
            var left = new Panel { Dock = DockStyle.Left, Width = 400, BackColor = AppTheme.Sidebar };

            AddTo(left, new Label
            {
                Text = "💰 PriceComp", Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = false, Bounds = new Rectangle(40, 60, 320, 50),
                TextAlign = ContentAlignment.MiddleLeft
            });
            AddTo(left, new Label
            {
                Text = "Compare prices. Save money.\nShop smarter across all major retailers.",
                Font = AppTheme.FontBody, ForeColor = AppTheme.SidebarText,
                AutoSize = false, Bounds = new Rectangle(40, 115, 320, 55)
            });

            var bullets = new[] {
                ("🔍","Search thousands of products"), ("📊","Compare prices across stores"),
                ("⭐","Filter by ratings & reviews"),  ("❤","Save your favorite finds"),
                ("🕐","Track recently viewed items"),
            };
            int y = 200;
            foreach (var (icon, txt) in bullets)
            {
                AddTo(left, new Label { Text = icon, Font = new Font("Segoe UI", 13f),
                    ForeColor = AppTheme.Primary, Bounds = new Rectangle(40, y, 32, 30), TextAlign = ContentAlignment.MiddleCenter });
                AddTo(left, new Label { Text = txt, Font = AppTheme.FontBody,
                    ForeColor = AppTheme.SidebarText, Bounds = new Rectangle(78, y, 290, 30), TextAlign = ContentAlignment.MiddleLeft });
                y += 38;
            }
            AddTo(left, new Label { Text = "v1.0  •  Free to use  •  No ads",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted,
                Bounds = new Rectangle(40, 510, 320, 22) });

            // ── Right panel ───────────────────────────────────────────────
            var right = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };

            int cx = 50; // left margin inside right panel

            AddTo(right, new Label { Text = "Welcome back",
                Font = AppTheme.FontTitle, ForeColor = AppTheme.TextPrimary,
                AutoSize = true, Location = new Point(cx, 90) });
            AddTo(right, new Label { Text = "Sign in to your account to continue",
                Font = AppTheme.FontBody, ForeColor = AppTheme.TextSecondary,
                AutoSize = true, Location = new Point(cx, 145) });

            // Username
            AddTo(right, MkLabel("Username", cx, 205));
            _tbUser = MkBox(cx, 230, right);
            _tbUser.PlaceholderText = "Enter your username";

            // Password
            AddTo(right, MkLabel("Password", cx, 278));
            _tbPass = MkBox(cx, 303, right);
            _tbPass.PasswordChar    = '●';
            _tbPass.PlaceholderText = "Enter your password";
            _tbPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
            _tbUser.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) _tbPass.Focus(); };

            // Show password checkbox
            var chk = new CheckBox { Text = "Show password", Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextSecondary, AutoSize = true,
                Location = new Point(cx, 348), Cursor = Cursors.Hand };
            chk.CheckedChanged += (s, e) => _tbPass.PasswordChar = chk.Checked ? '\0' : '●';
            AddTo(right, chk);

            // Error label
            _lblErr = new Label { Text = "", ForeColor = AppTheme.Danger, Font = AppTheme.FontSmall,
                AutoSize = false, Location = new Point(cx, 378), Size = new Size(340, 22) };
            AddTo(right, _lblErr);

            // Sign In button
            _btnLogin = new Button { Text = "Sign In",
                Location = new Point(cx, 410), Size = new Size(340, 44) };
            AppTheme.StylePrimaryButton(_btnLogin);
            _btnLogin.Font   = new Font("Segoe UI", 11f, FontStyle.Bold);
            _btnLogin.Height = 44;
            _btnLogin.Click += (s, e) => DoLogin();
            AddTo(right, _btnLogin);

            // Separator
            AddTo(right, new Label { Text = "─────────  or  ─────────",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted,
                AutoSize = false, Location = new Point(cx, 465), Size = new Size(340, 18),
                TextAlign = ContentAlignment.MiddleCenter });

            // Register button
            var btnReg = new Button { Text = "Create an Account",
                Location = new Point(cx, 492), Size = new Size(340, 38) };
            AppTheme.StyleSecondaryButton(btnReg);
            btnReg.Click += (s, e) => OpenRegister();
            AddTo(right, btnReg);

            // Hint
            AddTo(right, new Label { Text = "Demo: admin / Admin123!  or  demo / demo123",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted,
                AutoSize = true, Location = new Point(cx, 542) });

            Controls.Add(right);
            Controls.Add(left);
        }

        // ── Helpers ──────────────────────────────────────────────────────
        private static void AddTo(Control parent, Control child) => parent.Controls.Add(child);
        private static Label MkLabel(string text, int x, int y) =>
            new() { Text = text, Font = AppTheme.FontBold, ForeColor = AppTheme.TextPrimary,
                    AutoSize = true, Location = new Point(x, y) };

        private TextBox MkBox(int x, int y, Control parent)
        {
            var tb = new TextBox { Location = new Point(x, y), Size = new Size(340, 30) };
            AppTheme.StyleInput(tb);
            parent.Controls.Add(tb);
            return tb;
        }

        // ── Login logic ───────────────────────────────────────────────────
        private void DoLogin()
        {
            _lblErr.Text      = "";
            _btnLogin.Enabled = false;
            _btnLogin.Text    = "Signing in…";

            try
            {
                string? err = _auth.Login(_tbUser.Text, _tbPass.Text);
                if (err != null)
                {
                    _lblErr.Text      = "⚠ " + err;
                    _btnLogin.Enabled = true;
                    _btnLogin.Text    = "Sign In";
                    _tbPass.Focus();
                    return;
                }

                // Success — open main window
                var main = new MainForm(_auth);
                main.FormClosed += (s, e) => Application.Exit();
                main.Show();
                Hide();
            }
            catch (Exception ex)
            {
                _lblErr.Text      = "⚠ Error: " + ex.Message;
                _btnLogin.Enabled = true;
                _btnLogin.Text    = "Sign In";
            }
        }

        private void OpenRegister()
        {
            using var dlg = new RegisterForm(_auth);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _tbUser.Text = dlg.RegisteredUsername;
                _tbPass.Focus();
            }
        }
    }
}
