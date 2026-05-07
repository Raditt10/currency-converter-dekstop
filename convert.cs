using System;
using System.Collections.Generic;
using System.Linq;
using converter_rupiah.Config;
using converter_rupiah.Models;

namespace converter_rupiah
{
    /// <summary>
    /// Kelas untuk menangani logika konversi mata uang
    /// </summary>
    public class CurrencyConverter
    {
        private DatabaseHelper dbHelper;
        private List<Currency> currencies;
        private List<Period> periods;

        public CurrencyConverter()
        {
            // Gunakan connection string dari config
            dbHelper = new DatabaseHelper(AppConfig.ConnectionString);
            LoadDataFromDatabase();
        }

        public CurrencyConverter(string connectionString)
        {
            dbHelper = new DatabaseHelper(connectionString);
            LoadDataFromDatabase();
        }

        /// <summary>
        /// Load data dari database
        /// </summary>
        private void LoadDataFromDatabase()
        {
            try
            {
                currencies = dbHelper.GetAllCurrencies();
                periods = dbHelper.GetAllPeriods();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load data from database: {ex.Message}");
            }
        }

        /// <summary>
        /// Konversi mata uang berdasarkan data dari database
        /// </summary>
        public decimal Convert(decimal amount, int fromCurrencyId, int toCurrencyId, int periodId)
        {
            if (amount < 0)
                throw new ArgumentException("Jumlah tidak boleh negatif");

            if (fromCurrencyId == toCurrencyId)
                return amount;

            try
            {
                decimal rate = dbHelper.GetExchangeRate(periodId, fromCurrencyId, toCurrencyId);
                decimal result = amount * rate;
                return Math.Round(result, UIConfig.DecimalPlaces);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error converting currency: {ex.Message}");
            }
        }

        /// <summary>
        /// Ambil semua currency
        /// </summary>
        public List<Currency> GetAllCurrencies()
        {
            return currencies ?? new List<Currency>();
        }

        /// <summary>
        /// Ambil semua period
        /// </summary>
        public List<Period> GetAllPeriods()
        {
            return periods ?? new List<Period>();
        }

        /// <summary>
        /// Cari currency berdasarkan ID
        /// </summary>
        public Currency GetCurrencyById(int id)
        {
            return currencies?.FirstOrDefault(c => c.Id == id);
        }

        /// <summary>
        /// Cari period berdasarkan ID
        /// </summary>
        public Period GetPeriodById(int id)
        {
            return periods?.FirstOrDefault(p => p.Id == id);
        }

        /// <summary>
        /// Reload data dari database
        /// </summary>
        public void Reload()
        {
            LoadDataFromDatabase();
        }
    }
}
