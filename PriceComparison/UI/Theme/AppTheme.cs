namespace PriceComparison.UI.Theme
{
    public static class AppTheme
    {
        public static readonly Color Primary       = Color.FromArgb(15,  98, 254);
        public static readonly Color PrimaryDark   = Color.FromArgb(10,  72, 190);
        public static readonly Color PrimaryLight  = Color.FromArgb(232, 240, 255);
        public static readonly Color Accent        = Color.FromArgb(255, 107,  53);
        public static readonly Color Success       = Color.FromArgb(34,  197,  94);
        public static readonly Color Warning       = Color.FromArgb(234, 179,   8);
        public static readonly Color Danger        = Color.FromArgb(239,  68,  68);
        public static readonly Color Background    = Color.FromArgb(248, 249, 252);
        public static readonly Color Surface       = Color.White;
        public static readonly Color SurfaceDark   = Color.FromArgb(241, 243, 248);
        public static readonly Color Border        = Color.FromArgb(218, 222, 235);
        public static readonly Color TextPrimary   = Color.FromArgb( 17,  24,  39);
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128);
        public static readonly Color TextMuted     = Color.FromArgb(156, 163, 175);
        public static readonly Color Sidebar       = Color.FromArgb( 15,  23,  42);
        public static readonly Color SidebarText   = Color.FromArgb(226, 232, 240);
        public static readonly Color SidebarHover  = Color.FromArgb( 30,  41,  59);
        public static readonly Color SidebarActive = Color.FromArgb(15,  98, 254);

        public static readonly Font FontTitle   = new("Segoe UI", 24f, FontStyle.Bold);
        public static readonly Font FontHeading = new("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font FontSubhead = new("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font FontBody    = new("Segoe UI",  9.5f);
        public static readonly Font FontSmall   = new("Segoe UI",  8.5f);
        public static readonly Font FontBold    = new("Segoe UI",  9.5f, FontStyle.Bold);
        public static readonly Font FontNav     = new("Segoe UI", 10f);
        public static readonly Font FontNavBold = new("Segoe UI", 10f, FontStyle.Bold);

        public const int SidebarWidth  = 220;
        public const int NavItemHeight = 44;

        public static void StylePrimaryButton(Button b)
        {
            b.BackColor = Primary; b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Font = FontBold; b.Cursor = Cursors.Hand; b.Height = 38;
        }
        public static void StyleSecondaryButton(Button b)
        {
            b.BackColor = Surface; b.ForeColor = Primary;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Primary; b.FlatAppearance.BorderSize = 1;
            b.Font = FontBold; b.Cursor = Cursors.Hand; b.Height = 38;
        }
        public static void StyleDangerButton(Button b)
        {
            b.BackColor = Danger; b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Font = FontBold; b.Cursor = Cursors.Hand; b.Height = 38;
        }
        public static void StyleInput(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor   = Surface;
            tb.ForeColor   = TextPrimary;
            tb.Font        = FontBody;
            tb.Height      = 30;
        }
        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface; g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false; g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false; g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersHeight = 38; g.RowTemplate.Height = 34;
            g.Font = FontBody;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Border;
            g.ColumnHeadersDefaultCellStyle.BackColor = SurfaceDark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            g.ColumnHeadersDefaultCellStyle.Font = FontBold;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = SurfaceDark;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.EnableHeadersVisualStyles = false;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.DefaultCellStyle.BackColor = Surface;
            g.DefaultCellStyle.ForeColor = TextPrimary;
            g.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            g.DefaultCellStyle.SelectionForeColor = Primary;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        }
    }
}
