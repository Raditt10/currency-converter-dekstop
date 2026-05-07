using System;

namespace converter_rupiah.Config
{
    /// <summary>
    /// Kelas untuk mengelola konfigurasi aplikasi
    /// </summary>
    public static class AppConfig
    {
        // Connection string untuk database
        public static string ConnectionString { get; private set; }

        /// <summary>
        /// Inisialisasi konfigurasi aplikasi
        /// </summary>
        public static void Initialize()
        {
            // Opsi 1: Ambil dari app.config atau settings
            // ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // Opsi 2: Hardcode (untuk development)
            ConnectionString = GetConnectionString();
        }

        /// <summary>
        /// Dapatkan connection string
        /// Bisa diubah sesuai environment (development, production, dll)
        /// </summary>
        private static string GetConnectionString()
        {
            // Development
            string server = "localhost";           // Ganti dengan nama server kamu
            string database = "CurrencyConverter"; // Nama database
            string userName = "";                  // Kosongkan untuk Windows Authentication
            string password = "";                  // Kosongkan untuk Windows Authentication

            // Jika menggunakan Windows Authentication (recommended)
            string connString = $"Server={server};Database={database};Integrated Security=true;";

            // Jika menggunakan SQL Authentication, uncomment baris ini:
            // string connString = $"Server={server};Database={database};User Id={userName};Password={password};";

            return connString;
        }

        /// <summary>
        /// Set custom connection string (untuk testing atau override)
        /// </summary>
        public static void SetConnectionString(string connString)
        {
            if (string.IsNullOrWhiteSpace(connString))
                throw new ArgumentException("Connection string tidak boleh kosong");

            ConnectionString = connString;
        }

        /// <summary>
        /// Test koneksi ke database
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = 
                       new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Dapatkan informasi server database
        /// </summary>
        public static string GetDatabaseInfo()
        {
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = 
                       new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return $"Server: {conn.ServerVersion}, Database: {conn.Database}";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }

    /// <summary>
    /// Konfigurasi aplikasi untuk UI
    /// </summary>
    public static class UIConfig
    {
        // Ukuran default form
        public static int DefaultFormWidth { get; } = 800;
        public static int DefaultFormHeight { get; } = 600;

        // Font settings
        public static string DefaultFontName { get; } = "Segoe UI";
        public static int DefaultFontSize { get; } = 10;

        // Angka desimal untuk hasil konversi
        public static int DecimalPlaces { get; } = 3;

        // Format currency
        public static string CurrencyFormat { get; } = "N3";
    }
}
