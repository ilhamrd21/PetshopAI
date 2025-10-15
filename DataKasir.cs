using System;
using System.Windows.Forms;

namespace PetshopAI
{
    public partial class DataKasir : Form
    {
        public DataKasir()
        {
            InitializeComponent();
        }

        private void DataKasir_Load(object sender, EventArgs e)
        {
            // Nanti bisa diisi logic ambil data dari database
        }

        // Tombol Dashboard
        private void buttonDashboard_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminForm adminForm = new AdminForm();
            adminForm.FormClosed += (s, args) => this.Close();
            adminForm.Show();
        }

        // Tombol Data Produk
        private void buttonProduk_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProdukForm produkForm = new ProdukForm();
            produkForm.FormClosed += (s, args) => this.Close();
            produkForm.Show();
        }

        // Tombol Data Kasir
        private void buttonKasir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kamu sedang berada di halaman Data Kasir.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Tombol Laporan
        private void buttonLaporan_Click(object sender, EventArgs e)
        {
            this.Hide();
            Laporan laporanForm = new Laporan();
            laporanForm.FormClosed += (s, args) => this.Close();
            laporanForm.Show();
        }

        // Tombol Logout
        private void buttonLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        // ✅ Tombol Tambah Kasir → buka form TambahKasir
        private void btnTambah_Click(object sender, EventArgs e)
        {
            // Jangan hide form dulu
            TambahKasir tambahKasir = new TambahKasir();
            tambahKasir.StartPosition = FormStartPosition.CenterScreen; // biar muncul di tengah
            tambahKasir.ShowDialog(); // tampil di atas DataKasir
        }

    }
}
