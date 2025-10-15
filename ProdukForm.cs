using System;
using System.Windows.Forms;

namespace PetshopAI
{
    public partial class ProdukForm : Form
    {
        public ProdukForm()
        {
            InitializeComponent();

            // Tambahkan event handler tombol sidebar
            this.button1.Click += new System.EventHandler(this.button1_Click); // Dashboard
            this.button2.Click += new System.EventHandler(this.button2_Click); // Produk
            this.button3.Click += new System.EventHandler(this.button3_Click); // Data Kasir
            this.button4.Click += new System.EventHandler(this.button4_Click); // Laporan
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click); // Logout

            // Event tombol tambah produk (ini penting!)
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
        }

        private void ProdukForm_Load(object sender, EventArgs e)
        {
            // Kalau nanti mau load produk ke DataGridView, tambahkan di sini
        }

        // === Tombol Tambah Produk ===
        private void btnTambah_Click(object sender, EventArgs e)
        {
            // Buka form TambahProdukForm
            TambahProdukForm tambahProdukForm = new TambahProdukForm();
            tambahProdukForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            tambahProdukForm.Show();
        }

        // === NAVIGASI SIDEBAR ===

        // Dashboard
        private void button1_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.Show();
            this.Hide();
        }

        // Data Produk (halaman ini sendiri)
        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kamu sudah ada di halaman Data Produk.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Event tambahan untuk elemen desain
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox5_Click(object sender, EventArgs e) { }
    }
}
