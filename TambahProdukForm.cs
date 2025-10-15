using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PetshopAI
{
    public partial class TambahProdukForm : Form
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;database=petshop;uid=root;pwd=;");

        public TambahProdukForm()
        {
            InitializeComponent();

            // === Tambah event handler sidebar ===
            this.button1.Click += new System.EventHandler(this.button1_Click); // Dashboard
            this.button2.Click += new System.EventHandler(this.button2_Click); // Data Produk
            this.button3.Click += new System.EventHandler(this.button3_Click); // Data Kasir
            this.button4.Click += new System.EventHandler(this.button4_Click); // Laporan
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click); // Logout

            // === Event tombol simpan ===
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
        }

        private void TambahProdukForm_Load(object sender, EventArgs e)
        {
            // Tambahkan kategori (bisa diambil dari database juga)
            comboBox1.Items.Add("Makanan");
            comboBox1.Items.Add("Aksesoris");
            comboBox1.Items.Add("Obat");
            comboBox1.Items.Add("Lainnya");
        }

        // === Simpan Data Produk ===
        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(comboBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox1.Text) || // nama produk
                    string.IsNullOrWhiteSpace(textBox2.Text))   // harga
                {
                    MessageBox.Show("Semua field wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn.Open();

                // generate kode_produk otomatis (misal PK001, PK002, dst)
                string kodeProduk = "PK" + DateTime.Now.ToString("yyyyMMddHHmmss");

                string query = @"INSERT INTO produk 
                                (kode_produk, nama_produk, kategori, harga, stok, deskripsi) 
                                VALUES (@kode, @nama, @kategori, @harga, @stok, @deskripsi)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kode", kodeProduk);
                cmd.Parameters.AddWithValue("@nama", textBox1.Text);
                cmd.Parameters.AddWithValue("@kategori", comboBox1.Text);
                cmd.Parameters.AddWithValue("@harga", Convert.ToDecimal(textBox2.Text));
                cmd.Parameters.AddWithValue("@stok", 0); // stok default 0
                cmd.Parameters.AddWithValue("@deskripsi", "Belum ada deskripsi");
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Produk berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }

        // === Fungsi Navigasi Sidebar ===

        // Dashboard
        private void button1_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.Show();
            this.Hide();
        }

        // Data Produk
        private void button2_Click(object sender, EventArgs e)
        {
            ProdukForm produkForm = new ProdukForm();
            produkForm.Show();
            this.Hide();
        }

        // Data Kasir
        private void button3_Click(object sender, EventArgs e)
        {
            DataKasir dataKasir = new DataKasir();
            dataKasir.Show();
            this.Hide();
        }

        // Laporan
        private void button4_Click(object sender, EventArgs e)
        {
            Laporan laporan = new Laporan();
            laporan.Show();
            this.Hide();
        }

        // Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah kamu yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }
    }
}
