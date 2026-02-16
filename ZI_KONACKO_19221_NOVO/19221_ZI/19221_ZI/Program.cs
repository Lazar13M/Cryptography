using _19221_ZI.Helpers;

namespace _19221_ZI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Kreiraj sve potrebne foldere
            try
            {
                CryptoConfig.InitializeAllDirectories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Startup Error");
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}