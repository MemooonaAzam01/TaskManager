using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using WindowsFormsApp1.database;

namespace WindowsFormsApp1
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        // This runs automatically when the form opens
        private void UserForm_Load(object sender, EventArgs e)
        {
            // Make the task list visible right from the start
            lstTasks.Visible = true;
        }

        // This button opens the full dashboard view
        private void btnViewAllTasks_Click(object sender, EventArgs e)
        {
            TaskList tl = new TaskList();
            tl.Show();
            this.Hide();
        }

        // This button saves a new task to the database
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            // Validate that text box and combo box are not empty
            if (!string.IsNullOrWhiteSpace(txtTask.Text) && cmbCategory.SelectedItem != null)
            {
                string task = txtTask.Text;
                string category = cmbCategory.SelectedItem.ToString();
                string dueDate = dtpDueDate.Value.ToShortDateString();
                string status = "";

                // Check if the urgent checkbox is ticked
                if (chkUrgent.Checked)
                    status += "🚨 Urgent ";

                // Check if the completed checkbox is ticked
                if (chkCompleted.Checked)
                    status += "✔ Completed ";

                // Set status to pending if no checkbox is ticked
                if (string.IsNullOrWhiteSpace(status))
                    status = "⏳ Pending";

                // Display the new task in the ListBox immediately
                lstTasks.Items.Add($"📌 {task} | 📂 {category} | ⏰ {dueDate} | 🚦 {status}");

                try
                {
                    // Open safe connection with SQLite database helper
                    using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
                    {
                        con.Open();

                        string query = "INSERT INTO [TaskList] (Tasks, Category, CompletionDate, Status) VALUES (@t, @c, @d, @s)";

                        // Insert values using safe parameters to prevent sql bugs
                        using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@t", task);
                            cmd.Parameters.AddWithValue("@c", category);
                            cmd.Parameters.AddWithValue("@d", dueDate);
                            cmd.Parameters.AddWithValue("@s", status);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Reset all input fields to empty states
                    txtTask.Clear();
                    cmbCategory.SelectedIndex = -1;
                    chkUrgent.Checked = false;
                    chkCompleted.Checked = false;
                    dtpDueDate.Value = DateTime.Now;
                    txtTask.Focus();

                    // Show successful confirmation alert box
                    MessageBox.Show("Task Saved Successfully ✔💛");
                }
                catch (Exception ex)
                {
                    // Show error message if database save fails
                    MessageBox.Show("Saving Error: " + ex.Message);
                }
            }
            else
            {
                // Warning message if user leaves inputs blank
                MessageBox.Show("Please enter task and select category ❌");
            }
        }

        // Mini button logic removed as list is now open by default
        private void btnViewTask_Click(object sender, EventArgs e)
        {
            // No action needed here anymore
        }

        private void lstTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Left empty for item selection changes
        }

        // Handles user logout system operations safely
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to logout?",
               "Logout Confirmation",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
            );

            // If user selects yes, close current view and show login form
            if (result == DialogResult.Yes)
            {
                this.Hide();

                Form1 loginForm = new Form1();
                loginForm.Show();
            }
        }

        // Show quick user manual guide popup box
        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("✨ HOW TO USE PERSONAL TASK MANAGER ✨\n\n" +
               "💜 1. Enter your task in 'Task Name' box.\n" +
               "📁 2. Select category (Study, Work, Personal).\n" +
               "➕ 3. Click 'Add Task' to save your progress.\n" +
               "📋 4. Click 'View Tasks' to see your task list.\n" +
               "🗑️ 5. Select a task and click 'Remove Task' to delete it.\n" +
               "🚪 6. Use 'Logout' to safely exit the app.\n\n" +
               "🌟 Keep crushing your goals! 🌟",
               "🔮 Quick Guide & Instructions",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
        }

        // Show application details info popup box
        private void toolStripMenuItem3_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("🔮 PERSONAL TASK MANAGER APP 🔮\n\n" +
              "✨ This application helps users manage daily tasks easily.\n" +
              "💜 Users can add, view, and remove tasks by category.\n\n" +
              "📁 Categories include:\n" +
              "    📖 - Study\n" +
              "    💼 - Work\n" +
              "    👤 - Personal\n\n" +
              "💻 Developed beautifully as a Windows Forms project.",
              "ℹ️ About App",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information);
        }

      

        private void chkUrgent_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}