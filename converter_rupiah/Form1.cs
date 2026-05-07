using System;
using System.Collections.Generic;
using System.Windows.Forms;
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
                string connectionString = @"Server=localhost\SQLEXPRESS02;Database=CurrencyConverter;Integrated Security=true;Encrypt=false;";

                // Test koneksi database
                DatabaseHelper dbHelper = new DatabaseHelper(connectionString);
                if (!dbHelper.TestConnection())
                {
                    MessageBox.Show(
                        "Gagal terhubung ke database.\n\n" +
                        "Kemungkinan penyebab:\n" +
                        "1. SQL Server tidak berjalan\n" +
                        "2. Nama server salah (cek di SSMS)\n" +
                        "3. Database 'CurrencyConverter' belum dibuat\n\n" +
                        "Current connection string:\n" + connectionString,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Initialize CurrencyConverter
                converter = new CurrencyConverter(connectionString);

                // Load data ke combobox
                LoadCombos();

                // Set initial value
                textBox2.Text = "1";  // Origin Amount (visible textbox)
                textBox3.ReadOnly = true;  // Converted Amount (read only)

                // Load gambar exchange.png dari file
                string imagePath = System.IO.Path.Combine(Application.StartupPath, "assets", "exchange.png");
                if (System.IO.File.Exists(imagePath))
                {
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                    // Fallback: coba dari folder project source
                    string projectImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "assets", "exchange.png");
                    if (System.IO.File.Exists(projectImagePath))
                    {
                        pictureBox1.Image = Image.FromFile(projectImagePath);
                    }
                }

                // Setup pictureBox1 sebagai button swap
                pictureBox1.Cursor = Cursors.Hand;
                pictureBox1.MouseEnter += pictureBox1_MouseEnter;
                pictureBox1.MouseLeave += pictureBox1_MouseLeave;

                // Wire event handlers untuk auto-convert
                textBox2.TextChanged += textBox2_TextChanged;
                comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
                comboBox4.SelectedIndexChanged += comboBox4_SelectedIndexChanged;
                listTahun.SelectedIndexChanged += listTahun_SelectedIndexChanged;

                // Update label nama currency awal
                UpdateCurrencyLabels();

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

                comboBox3.DataSource = new List<Currency>(currencies);
                comboBox3.DisplayMember = "Abbreviation";
                comboBox3.ValueMember = "Id";

                comboBox4.DataSource = new List<Currency>(currencies);
                comboBox4.DisplayMember = "Abbreviation";
                comboBox4.ValueMember = "Id";

                // Set default: origin dan target harus beda
                if (comboBox4.Items.Count > 1)
                    comboBox4.SelectedIndex = 1;

                // Load periods
                var periods = converter.GetAllPeriods();
                listTahun.DataSource = new List<Period>(periods);
                listTahun.DisplayMember = "Name";
                listTahun.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        /// <summary>
        /// Update label nama currency berdasarkan dropdown yang dipilih
        /// </summary>
        private void UpdateCurrencyLabels()
        {
            try
            {
                // Update label Origin currency name
                if (comboBox3.SelectedItem is Currency fromCurrency)
                {
                    label6.Text = fromCurrency.Name;
                }

                // Update label Target currency name
                if (comboBox4.SelectedItem is Currency toCurrency)
                {
                    label7.Text = toCurrency.Name;
                }
            }
            catch
            {
                // Ignore saat loading
            }
        }

        /// <summary>
        /// Event saat user mengetik di textbox Origin Amount
        /// </summary>
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat combobox origin currency berubah
        /// </summary>
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCurrencyLabels();
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat combobox target currency berubah
        /// </summary>
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCurrencyLabels();
            ConvertCurrency();
        }

        /// <summary>
        /// Event saat period berubah
        /// </summary>
        private void listTahun_SelectedIndexChanged(object sender, EventArgs e)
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
                if (!decimal.TryParse(textBox2.Text, out decimal amount))
                {
                    textBox3.Text = "0";
                    return;
                }

                // Ambil nilai dari combobox (pakai control yang visible)
                if (comboBox3.SelectedValue == null || comboBox4.SelectedValue == null || listTahun.SelectedValue == null)
                    return;

                int fromCurrencyId = (int)comboBox3.SelectedValue;
                int toCurrencyId = (int)comboBox4.SelectedValue;
                int periodId = (int)listTahun.SelectedValue;

                // Validasi: currency asal dan tujuan harus berbeda
                if (fromCurrencyId == toCurrencyId)
                {
                    textBox3.Text = amount.ToString("N3");
                    return;
                }

                // Lakukan konversi
                decimal result = converter.Convert(amount, fromCurrencyId, toCurrencyId, periodId);

                // Tampilkan hasil dengan 3 desimal
                textBox3.Text = result.ToString("N3");
            }
            catch (Exception ex)
            {
                textBox3.Text = "Error";
                // Debug: uncomment untuk melihat error
                // MessageBox.Show($"Conversion Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Event pictureBox1 Click - Swap antara initial dan target currency
        /// </summary>
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Simpan index dari origin dan target
                int tempFromIndex = comboBox3.SelectedIndex;
                int tempToIndex = comboBox4.SelectedIndex;

                // Tukar currency dropdown
                comboBox3.SelectedIndex = tempToIndex;
                comboBox4.SelectedIndex = tempFromIndex;

                // Update label nama currency
                UpdateCurrencyLabels();

                // Trigger konversi ulang
                ConvertCurrency();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Event pictureBox1 Mouse Enter - hover effect
        /// </summary>
        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            // Ubah opacity atau efek hover
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.BackColor = Color.LightGray;
        }

        /// <summary>
        /// Event pictureBox1 Mouse Leave - restore normal state
        /// </summary>
        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.None;
            pictureBox1.BackColor = Color.Transparent;
        }

        /// <summary>
        /// Event label click (placeholder)
        /// </summary>
        private void label1_Click(object sender, EventArgs e)
        {
            // Placeholder
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            // Placeholder
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Placeholder
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Placeholder
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Placeholder
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            // Placeholder
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {
            // Placeholder
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // unused - comboBox2 is hidden behind panel2
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // unused - textBox1 is hidden behind panel2
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // unused - replaced by pictureBox1_Click_1
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // unused - replaced by pictureBox1_Click_1
        }
    }
}
