using System;
using System.Windows.Forms;

namespace PetshopAI
{
    public partial class Laporan : Form
    {
        public Laporan()
        {
            InitializeComponent();

            // Hubungkan semua tombol ke event-nya
            button1.Click += ButtonDashboard_Click;
            button2.Click += ButtonProduk_Click;
            button3.Click += ButtonKasir_Click;
            button4.Click += ButtonLaporan_Click;
            btnLogout.Click += BtnLogout_Click;
        }

        private void Laporan_Load(object sender, EventArgs e)
        {
            // Di sini nanti bisa diisi load data laporan
        }

        // === Dashboard ===
        private void ButtonDashboard_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminForm dashboard = new AdminForm();
            dashboard.Show();
        }

        // === Data Produk ===
        private void ButtonProduk_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProdukForm produkForm = new ProdukForm();
            produkForm.Show();
        }

        // === Data Kasir ===
        private void ButtonKasir_Click(object sender, EventArgs e)
        {
            this.Hide();
            DataKasir kasir = new DataKasir();
            kasir.Show();
        }

        // === Laporan (tetap di halaman ini) ===
        private void ButtonLaporan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kamu sudah di halaman Laporan!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // === Logout ===
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Yakin mau logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }
    }
}
