using System;
using System.Collections.Generic;
using System.Windows.Forms;
using converter_rupiah.Config;
using converter_rupiah.Models;

namespace converter_rupiah
{
    public partial class Form1 : Form
    {
        private CurrencyConverter converter;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Event saat form pertama kali dibuka/load
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Initialize AppConfig
                AppConfig.Initialize();

                // Test koneksi database
                if (!AppConfig.TestConnection())
                {
                    MessageBox.Show(
                        "Gagal terhubung ke database.\nPastikan SQL Server berjalan dan connection string benar.",
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Initialize CurrencyConverter dengan connection string dari config
                converter = new CurrencyConverter(AppConfig.ConnectionString);

                // Load data ke combobox
                LoadCombos();

                // Set initial value
                textBoxOriginAmount.Text = "1";
                textBoxConvertedAmount.ReadOnly = true;

                // Trigger awal conversion
                ConvertCurrency();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load data ke combobox dari database
        /// </summary>
        private void LoadCombos()
        {
            try
            {
                // Load currencies
                var currencies = converter.GetAllCurrencies();

                comboBoxOriginCurrency.DataSource = new List<Currency>(currencies);
                comboBoxOriginCurrency.DisplayMember = "Abbreviation";
                comboBoxOriginCurrency.ValueMember = "Id";
                comboBoxOriginCurrency.SelectedIndex = 15; // Default JPY (index 15)

                comboBoxConvertedCurrency.DataSource = new List<Currency>(currencies);
                comboBoxConvertedCurrency.DisplayMember = "Abbreviation";
                comboBoxConvertedCurrency.ValueMember = "Id";
                comboBoxConvertedCurrency.SelectedIndex = 13; // Default IDR (index 13)

                // Load periods
                var periods = converter.GetAllPeriods();
                comboBoxPeriod.DataSource = new List<Period>(periods);
                comboBoxPeriod.DisplayMember = "Name";
                comboBoxPeriod.ValueMember = "Id";
                comboBoxPeriod.SelectedIndex = 0; // Default January 2023
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        /// <summary>
        /// Event saat user mengetik di textbox Origin Amount
        /// </summary>
        private void textBoxOriginAmount_TextChanged(object sender, EventArgs e)
        {
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat combobox Origin Currency berubah
        /// </summary>
        private void comboBoxOriginCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat combobox Converted Currency berubah
        /// </summary>
        private void comboBoxConvertedCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat combobox Period berubah
        /// </summary>
        private void comboBoxPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertCurrency();
        }

        /// <summary>
        /// Fungsi untuk melakukan konversi
        /// </summary>
        private void ConvertCurrency()
        {
            if (converter == null)
                return;

            try
            {
                // Validasi input
                if (!decimal.TryParse(textBoxOriginAmount.Text, out decimal amount))
                {
                    textBoxConvertedAmount.Text = "0";
                    return;
                }

                // Ambil nilai dari combobox
                int fromCurrencyId = (int)comboBoxOriginCurrency.SelectedValue;
                int toCurrencyId = (int)comboBoxConvertedCurrency.SelectedValue;
                int periodId = (int)comboBoxPeriod.SelectedValue;

                // Lakukan konversi
                decimal result = converter.Convert(amount, fromCurrencyId, toCurrencyId, periodId);

                // Tampilkan hasil dengan format currency
                textBoxConvertedAmount.Text = result.ToString(UIConfig.CurrencyFormat);

                // Update label nama mata uang (optional)
                UpdateCurrencyLabels(fromCurrencyId, toCurrencyId);
            }
            catch (Exception ex)
            {
                textBoxConvertedAmount.Text = "Error";
                // Uncomment untuk debug:
                // MessageBox.Show($"Conversion Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Update label nama mata uang
        /// </summary>
        private void UpdateCurrencyLabels(int fromCurrencyId, int toCurrencyId)
        {
            try
            {
                var fromCurrency = converter.GetCurrencyById(fromCurrencyId);
                var toCurrency = converter.GetCurrencyById(toCurrencyId);

                if (fromCurrency != null)
                    labelOriginCurrency.Text = fromCurrency.Name;

                if (toCurrency != null)
                    labelConvertedCurrency.Text = toCurrency.Name;
            }
            catch
            {
                // Silent fail - jika tidak bisa update label, lanjut saja
            }
        }

        /// <summary>
        /// Event button Swap - tukar mata uang asal dan tujuan
        /// </summary>
        private void buttonSwap_Click(object sender, EventArgs e)
        {
            try
            {
                // Tukar currency
                int tempFromId = (int)comboBoxOriginCurrency.SelectedValue;
                int tempToId = (int)comboBoxConvertedCurrency.SelectedValue;

                comboBoxOriginCurrency.SelectedValue = tempToId;
                comboBoxConvertedCurrency.SelectedValue = tempFromId;

                // Tukar amount (optional)
                string tempAmount = textBoxOriginAmount.Text;
                textBoxOriginAmount.Text = textBoxConvertedAmount.Text;
                textBoxConvertedAmount.Text = tempAmount;

                // Trigger konversi ulang
                ConvertCurrency();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Event button Edit - untuk edit exchange rate (optional feature)
        /// </summary>
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Feature untuk edit exchange rate belum diimplementasikan.",
                "Info",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        /// <summary>
        /// Event label click (untuk reference saja, bisa dihapus)
        /// </summary>
        private void label1_Click(object sender, EventArgs e)
        {
            // Placeholder
        }
    }
}
