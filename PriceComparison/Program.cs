using PriceComparison.Core.Services;
using PriceComparison.UI.Forms;

namespace PriceComparison
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Application.ThreadException += (s, e) =>
                MessageBox.Show(e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Initialise SQLite database (creates file + seeds data on first run)
            try
            {
                DatabaseService.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialisation failed:\n{ex.Message}",
                                "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var auth = new AuthService();
            Application.Run(new LoginForm(auth));
        }
    }
}
