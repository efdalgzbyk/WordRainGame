namespace WordRainGame
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            WordRainGame.Data.DatabaseHelper.Baslat(); // Ilk once bu fonksiyonu baslatiyoruz.
            Application.Run(new WordRainGame.Forms.FormGiris());
        }
    }
}