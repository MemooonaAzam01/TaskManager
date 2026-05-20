using System;
using System.Data.SQLite;
using System.Windows.Forms;
using WindowsFormsApp1.database;

namespace WindowsFormsApp1
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            // Auto load when form opens
            this.Load += AdminForm_Load;
        }

        // =========================
        // FORM LOAD
        // =========================
        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadTotalUsers();
        }

        // =========================
        // LOAD USERS (ALL EXCEPT ADMIN)
        // =========================
        private void LoadUsers()
        {
            lstUsers.Items.Clear();

            using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
            {
                con.Open();

                // SHOW ALL USERS EXCEPT ADMIN
                string query = "SELECT Email, Role FROM Users WHERE Role != 'Admin'";

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    lstUsers.Items.Add(email + " | " + role);
                }
            }
        }

        // =========================
        // TOTAL USERS (EXCEPT ADMIN)
        // =========================
        private void LoadTotalUsers()
        {
            using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Role != 'Admin'";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                lblTotalUsers.Text = "Total Users: " + count;
            }
        }

        // =========================
        // DELETE USER
        // =========================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem == null)
            {
                MessageBox.Show("Please select a user first!");
                return;
            }

            string selected = lstUsers.SelectedItem.ToString();
            string email = selected.Split('|')[0].Trim();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
            {
                con.Open();

                string query = "DELETE FROM Users WHERE Email=@e";

                SQLiteCommand cmd = new SQLiteCommand(query, con);
                cmd.Parameters.AddWithValue("@e", email);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User deleted successfully ✔");

            // Refresh UI
            LoadUsers();
            LoadTotalUsers();
        }

        // Optional event (not used)
        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            // 1. Form1 (Login form) ka naya instance/object banayein
            Form1 loginForm = new Form1();

            // 2. Login form ko screen par show karein
            loginForm.Show();

            // 3. Current Admin form ko band (close) kar dein
            this.Close();
        }
    }
}