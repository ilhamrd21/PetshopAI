using System;
using System.Windows.Forms;

namespace PetshopAI
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            button3.Click += btnKasir_Click;
            button4.Click += btnLaporan_Click;
 
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Inisialisasi kalau dibutuhkan
        }

        // === EVENT LOGOUT ===
        private void btnLogout_Click(object sender, EventArgs e)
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

        // === EVENT PINDAH KE DATA PRODUK ===
        private void btnProduk_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProdukForm produkForm = new ProdukForm();
            produkForm.FormClosed += (s, args) => this.Show(); // balik ke dashboard saat produk form ditutup
            produkForm.Show();
        }

        // === EVENT PINDAH KE DATA KASIR ===
        private void btnKasir_Click(object sender, EventArgs e)
        {
            this.Hide();
            DataKasir dataKasirForm = new DataKasir();
            dataKasirForm.FormClosed += (s, args) => this.Show(); // balik ke dashboard saat form ditutup
            dataKasirForm.Show();
        }

        // === EVENT PINDAH KE LAPORAN ===
        private void btnLaporan_Click(object sender, EventArgs e)
        {
            this.Hide();
            Laporan laporanForm = new Laporan();
            laporanForm.FormClosed += (s, args) => this.Show(); // balik ke dashboard setelah form laporan ditutup
            laporanForm.Show();
        }


        private void panel6_Paint(object sender, PaintEventArgs e)
        {
            // Kosongin aja biar gak error event
        }
    }
}
