using PriceComparison.Core.Services;
using PriceComparison.UI.Theme;

namespace PriceComparison.UI.Forms
{
    public class RegisterForm : Form
    {
        private readonly AuthService _auth;
        public  string   RegisteredUsername { get; private set; } = "";

        private TextBox _tbUser = null!, _tbEmail = null!, _tbPass = null!, _tbConf = null!;
        private Label   _lblErr = null!;
        private Button  _btnReg = null!;

        public RegisterForm(AuthService auth)
        {
            _auth = auth;
            Build();
        }

        private void Build()
        {
            Text = "Create Account"; Size = new Size(460, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.Background; Font = AppTheme.FontBody;

            Controls.Add(new Label { Text = "Create your account", Font = AppTheme.FontHeading,
                ForeColor = AppTheme.TextPrimary, AutoSize = true, Location = new Point(40, 28) });

            int y = 82;
            _tbUser  = Field("Username",         ref y);
            _tbEmail = Field("Email address",    ref y);
            _tbPass  = Field("Password",         ref y); _tbPass.PasswordChar = '●';
            _tbConf  = Field("Confirm Password", ref y); _tbConf.PasswordChar = '●';

            Controls.Add(new Label { Text = "Password must be at least 6 characters.",
                Font = AppTheme.FontSmall, ForeColor = AppTheme.TextMuted,
                AutoSize = true, Location = new Point(40, y - 4) });

            _lblErr = new Label { Text = "", ForeColor = AppTheme.Danger,
                Font = AppTheme.FontSmall, Size = new Size(380, 36),
                Location = new Point(40, y + 14) };
            Controls.Add(_lblErr);

            _btnReg = new Button { Text = "Create Account",
                Bounds = new Rectangle(40, y + 58, 180, 40) };
            AppTheme.StylePrimaryButton(_btnReg);
            _btnReg.Click += DoRegister;
            Controls.Add(_btnReg);

            var btnCancel = new Button { Text = "Cancel",
                Bounds = new Rectangle(234, y + 58, 180, 40) };
            AppTheme.StyleSecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private TextBox Field(string label, ref int y)
        {
            Controls.Add(new Label { Text = label, Font = AppTheme.FontBold,
                ForeColor = AppTheme.TextPrimary, AutoSize = true, Location = new Point(40, y) });
            y += 22;
            var tb = new TextBox { Location = new Point(40, y), Size = new Size(380, 30) };
            AppTheme.StyleInput(tb);
            Controls.Add(tb);
            y += 50;
            return tb;
        }

        private void DoRegister(object? s, EventArgs e)
        {
            _lblErr.Text = ""; _btnReg.Enabled = false; _btnReg.Text = "Creating…";
            string? err = _auth.Register(_tbUser.Text, _tbEmail.Text, _tbPass.Text, _tbConf.Text);
            if (err != null)
            {
                _lblErr.Text = "⚠ " + err; _btnReg.Enabled = true; _btnReg.Text = "Create Account";
                return;
            }
            RegisteredUsername = _tbUser.Text.Trim();
            MessageBox.Show("Account created! You can now sign in.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK; Close();
        }
    }
}
