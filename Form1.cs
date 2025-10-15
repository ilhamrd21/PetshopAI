using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PetshopAI
{
    public partial class LoginForm : Form
    {
        string connectionString = "server=localhost;database=petshop;uid=root;pwd=;";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Masukkan username dan password.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT role FROM users WHERE username=@user AND password=@pass";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string role = result.ToString();
                        MessageBox.Show($"Login berhasil sebagai {role}");

                        Form nextForm = null;
                        if (role == "admin") nextForm = new AdminForm();
                        else if (role == "kasir") nextForm = new KasirForm();
                        else if (role == "owner") nextForm = new OwnerForm();

                        if (nextForm != null)
                        {
                            nextForm.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Username atau password salah!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error koneksi: " + ex.Message);
                }
            }
        }
    }
}
