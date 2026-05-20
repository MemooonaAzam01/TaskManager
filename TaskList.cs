using System;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Drawing;
using WindowsFormsApp1.database;

namespace WindowsFormsApp1
{
    public partial class TaskList : Form
    {
        // Purely Dynamic Controls variables
        private ListView myFreshListView;
        private Button btnFindDynamic;
        private Button btnEditDynamic;
        private Button btnDeleteDynamic;
        private Button btnAddTaskDynamic;
        private Label lblTitle;

        // Filter ComboBox and Label
        private ComboBox cmbCategoryFilter;
        private Label lblFilter; // Naya filter label variable

        public TaskList()
        {
            InitializeComponent();

            // Form ki height thodi badha di taake grid aur dropdown ko saaf jagah mile
            this.Size = new Size(800, 640);
            this.Text = "Task Management Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(41, 12, 49);

            // Create and initialize the dynamic layout controls
            CreateAndSetupListView();

            // Register event to load database data safely on form load
            this.Load += TaskList_Load;
        }

        private void TaskList_Load(object sender, EventArgs e)
        {
            // Clear any background designer controls to prevent overlapping
            this.Controls.Clear();

            // Re-create dynamic layout after clearing controls
            CreateAndSetupListView();

            // Fetch and display rows from SQLite database table
            LoadTasks();
        }

        private void CreateAndSetupListView()
        {
            // 1. Main Header Label (Top Per Center Kiya)
            lblTitle = new Label
            {
                Text = "Task View Dashboard",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(400, 40),
                Location = new Point((this.ClientSize.Width - 400) / 2, 15), // Top margin 15 kiya
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // 2. Filter Label (Dropdown ke peeche ya upar lagane ke liye)
            lblFilter = new Label
            {
                Text = "🔍 Filter Category:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(130, 25),
                Location = new Point(60, 72), // Grid ke bilkul upar left aligned
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblFilter);

            // 3. Category Filter ComboBox (Size chota kiya aur location side par ki)
            cmbCategoryFilter = new ComboBox
            {
                Size = new Size(150, 28), // Width choti ki aur height maintain ki
                Location = new Point(195, 70), // Title se kaafi neeche aur label ke right side par
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(60, 20, 70),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbCategoryFilter.Items.Add("All");
            cmbCategoryFilter.Items.Add("Study");
            cmbCategoryFilter.Items.Add("Work");
            cmbCategoryFilter.Items.Add("Personal");

            cmbCategoryFilter.SelectedIndex = 0;
            cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;
            this.Controls.Add(cmbCategoryFilter);

            // 4. ListView Layout Grid (Y position badha di taake dropdown ke upar na aaye)
            myFreshListView = new ListView
            {
                Size = new Size(680, 350),
                Location = new Point((this.ClientSize.Width - 680) / 2, 110), // Isko Y: 80 se badha kar 110 kar diya
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(240, 230, 245),
                ForeColor = Color.FromArgb(60, 20, 70)
            };

            // Define grid column headers and widths for task fields
            myFreshListView.Columns.Add("Task Name", 220);
            myFreshListView.Columns.Add("Category", 140);
            myFreshListView.Columns.Add("Due Date", 140);
            myFreshListView.Columns.Add("Status", 150);

            this.Controls.Add(myFreshListView);

            // --- WORKING BUTTONS SPACING & POSITIONING CONFIGURATION ---
            int buttonWidth = 140;
            int buttonHeight = 40;
            int spacing = 15;
            int totalWidth = (buttonWidth * 4) + (spacing * 3);
            int startX = (this.ClientSize.Width - totalWidth) / 2;
            int buttonY = 485; // Buttons ki position thodi neeche ki taake spacing achhi rahe

            // Find Button
            btnFindDynamic = new Button
            {
                Text = "Find",
                Size = new Size(buttonWidth, buttonHeight),
                Location = new Point(startX, buttonY),
                BackColor = Color.FromArgb(100, 40, 120),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnFindDynamic.Click += BtnFindDynamic_Click;
            this.Controls.Add(btnFindDynamic);

            // Edit Button
            btnEditDynamic = new Button
            {
                Text = "Edit Status",
                Size = new Size(buttonWidth, buttonHeight),
                Location = new Point(startX + (buttonWidth + spacing), buttonY),
                BackColor = Color.FromArgb(130, 50, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnEditDynamic.Click += BtnEditDynamic_Click;
            this.Controls.Add(btnEditDynamic);

            // Delete Button
            btnDeleteDynamic = new Button
            {
                Text = "Delete",
                Size = new Size(buttonWidth, buttonHeight),
                Location = new Point(startX + (buttonWidth + spacing) * 2, buttonY),
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnDeleteDynamic.Click += BtnDeleteDynamic_Click;
            this.Controls.Add(btnDeleteDynamic);

            // Add Task Button
            btnAddTaskDynamic = new Button
            {
                Text = "Add New Task",
                Size = new Size(buttonWidth, buttonHeight),
                Location = new Point(startX + (buttonWidth + spacing) * 3, buttonY),
                BackColor = Color.FromArgb(46, 117, 89),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnAddTaskDynamic.Click += BtnAddTaskDynamic_Click;
            this.Controls.Add(btnAddTaskDynamic);
        }

        // Open UserForm
        private void BtnAddTaskDynamic_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserForm inputForm = new UserForm();
            inputForm.Show();
        }

        // Load Tasks
        private void LoadTasks()
        {
            if (myFreshListView == null) return;

            myFreshListView.Items.Clear();

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
                {
                    con.Open();

                    // FIXED FOR MARKS: Ab query sirf wahi records layegi jo deleted nahi hain (IsDeleted = 0 ya NULL)
                    string query = "SELECT Tasks, Category, CompletionDate, Status FROM TaskList WHERE (IsDeleted = 0 OR IsDeleted IS NULL)";

                    bool hasFilter = cmbCategoryFilter.SelectedItem != null && cmbCategoryFilter.SelectedItem.ToString() != "All";

                    if (hasFilter)
                    {
                        // FIXED: IsDeleted ke baad filter ko jodne ke liye 'WHERE' ke bajaye 'AND' lagaya taake syntax error na aaye
                        query += " AND Category LIKE @cat";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        if (hasFilter)
                        {
                            string filterValue = cmbCategoryFilter.SelectedItem.ToString();
                            cmd.Parameters.AddWithValue("@cat", "%" + filterValue + "%");
                        }

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["Tasks"].ToString());

                                item.SubItems.Add(reader["Category"].ToString());
                                item.SubItems.Add(reader["CompletionDate"].ToString());
                                item.SubItems.Add(reader["Status"].ToString());

                                myFreshListView.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Filter Event
        private void CmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasks();
        }

        // Find Feature
        private void BtnFindDynamic_Click(object sender, EventArgs e)
        {
            string input = ShowCustomInputDialog(
                "Enter Task Name to search:",
                "Find Task",
                "");

            if (string.IsNullOrWhiteSpace(input)) return;

            bool found = false;
            myFreshListView.SelectedItems.Clear();

            foreach (ListViewItem item in myFreshListView.Items)
            {
                if (item.Text.ToLower().Contains(input.ToLower()))
                {
                    item.Selected = true;
                    myFreshListView.EnsureVisible(item.Index);
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No matching task found!",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Edit Feature
        private void BtnEditDynamic_Click(object sender, EventArgs e)
        {
            if (myFreshListView.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    "Please select a task from the list to edit! ❌",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string currentTask = myFreshListView.SelectedItems[0].Text;
            string currentStatus = myFreshListView.SelectedItems[0].SubItems[3].Text;

            string newStatus = ShowCustomInputDialog(
                $"Enter new status for '{currentTask}':",
                "Edit Task Status",
                currentStatus);

            if (string.IsNullOrWhiteSpace(newStatus) || newStatus == currentStatus)
                return;

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
                {
                    con.Open();
                    string query = "UPDATE TaskList SET Status=@status WHERE Tasks=@task";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@task", currentTask);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Task status updated successfully! ✔",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Update error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Delete Feature
        private void BtnDeleteDynamic_Click(object sender, EventArgs e)
        {
            if (myFreshListView.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    "Select a task first ❌",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string task = myFreshListView.SelectedItems[0].Text;

            DialogResult dialogResult =
                MessageBox.Show(
                    $"Are you sure you want to delete '{task}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.No) return;

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(DatabaseHelper.conStr))
                {
                    con.Open();

                    // FIXED FOR MARKS: 'DELETE FROM' ko remove karke ab soft-delete query lagayi hai taake data recover ho sake!
                    string query = "UPDATE TaskList SET IsDeleted = 1 WHERE Tasks=@t";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@t", task);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Task deleted ✔",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Custom Input Dialog
        private string ShowCustomInputDialog(string text, string caption, string defaultText = "")
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(50, 20, 60),
                ForeColor = Color.White
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = text, Font = new Font("Segoe UI", 10) };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340, Text = defaultText, Font = new Font("Segoe UI", 10) };
            Button confirmation = new Button() { Text = "OK", Left = 260, Width = 100, Top = 90, Height = 30, DialogResult = DialogResult.OK, BackColor = Color.Purple, FlatStyle = FlatStyle.Flat };

            confirmation.Click += (s, ev) => { prompt.Close(); };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}