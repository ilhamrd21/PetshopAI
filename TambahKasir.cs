using System;
using System.Windows.Forms;

namespace PetshopAI
{
    public partial class TambahKasir : Form
    {
        public TambahKasir()
        {
            InitializeComponent();

            // Aktifkan semua tombol sidebar agar bisa berfungsi
            button9.Click += button9_Click; // Dashboard
            button8.Click += button8_Click; // Data Produk
            button7.Click += button7_Click; // Data Kasir
            button6.Click += button6_Click; // Laporan
            button5.Click += button5_Click; // Logout

            // Tombol simpan
            button10.Click += button10_Click;
        }

        // =============================
        // === Event Tombol Sidebar ===
        // =============================

        private void button9_Click(object sender, EventArgs e) // Dashboard
        {
            this.Hide();
            AdminForm adminForm = new AdminForm();
            adminForm.FormClosed += (s, args) => this.Show();
            adminForm.Show();
        }

        private void button8_Click(object sender, EventArgs e) // Data Produk
        {
            this.Hide();
            ProdukForm produkForm = new ProdukForm();
            produkForm.FormClosed += (s, args) => this.Show();
            produkForm.Show();
        }

        private void button7_Click(object sender, EventArgs e) // Data Kasir
        {
            this.Hide();
            DataKasir dataKasir = new DataKasir();
            dataKasir.FormClosed += (s, args) => this.Show();
            dataKasir.Show();
        }

        private void button6_Click(object sender, EventArgs e) // Laporan
        {
            this.Hide();
            Laporan laporan = new Laporan();
            laporan.FormClosed += (s, args) => this.Show();
            laporan.Show();
        }

        private void button5_Click(object sender, EventArgs e) // Logout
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

        // =============================
        // === Tombol Simpan ===========
        // =============================
        private void button10_Click(object sender, EventArgs e)
        {
            string nama = comboBox2.Text;
            string jenisKelamin = textBox4.Text;
            DateTime tanggalMasuk = dateTimePicker2.Value;
            string kasir = textBox3.Text;

            MessageBox.Show(
                $"Data kasir berhasil disimpan!\n\nNama: {nama}\nJenis Kelamin: {jenisKelamin}\nTanggal Masuk: {tanggalMasuk.ToShortDateString()}\nKasir: {kasir}",
                "Sukses",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void TambahKasir_Load(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
    }
}
