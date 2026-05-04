using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class TouristForm : Form
    {
        private TextBox txtID, txtName, txtContact, txtEmail, txtNationality;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private DataGridView dgv;
        private TextBox txtSearch;

        public TouristForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Tourist Management";
            this.Size = new Size(860, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 255);

            // ── Header ──────────────────────────────────────────────
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(52, 152, 219) };
            Label lblTitle = new Label
            {
                Text = "👤  Tourist Management",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true, Location = new Point(15, 12)
            };
            pnlHeader.Controls.Add(lblTitle);

            // ── Form Fields Panel ────────────────────────────────────
            GroupBox grpForm = new GroupBox
            {
                Text = "Tourist Details",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 65),
                Size = new Size(820, 170)
            };

            // Row 1
            AddLabel(grpForm, "Tourist ID:", 15, 30);
            txtID = AddTextBox(grpForm, 120, 27, 100, true);

            AddLabel(grpForm, "Full Name:", 240, 30);
            txtName = AddTextBox(grpForm, 340, 27, 200);

            AddLabel(grpForm, "Contact No.:", 560, 30);
            txtContact = AddTextBox(grpForm, 660, 27, 140);

            // Row 2
            AddLabel(grpForm, "Email:", 15, 75);
            txtEmail = AddTextBox(grpForm, 120, 72, 200);

            AddLabel(grpForm, "Nationality:", 340, 75);
            txtNationality = AddTextBox(grpForm, 440, 72, 150);

            // Buttons row
            btnAdd    = MakeButton("➕ Add",    Color.FromArgb(46, 204, 113),  new Point(15, 125));
            btnUpdate = MakeButton("✏️ Update", Color.FromArgb(52, 152, 219),  new Point(130, 125));
            btnDelete = MakeButton("🗑 Delete", Color.FromArgb(231, 76, 60),   new Point(245, 125));
            btnClear  = MakeButton("🔄 Clear",  Color.FromArgb(149, 165, 166), new Point(360, 125));

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();

            grpForm.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // ── Search ───────────────────────────────────────────────
            Panel pnlSearch = new Panel { Location = new Point(15, 245), Size = new Size(820, 35) };
            Label lblSearch = new Label { Text = "Search:", AutoSize = true, Location = new Point(0, 8), Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(65, 4), Size = new Size(250, 28), Font = new Font("Segoe UI", 10) };
            btnSearch = new Button
            {
                Text = "🔍 Search", Location = new Point(325, 2), Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9)
            };
            btnSearch.Click += (s, e) => SearchData();
            txtSearch.TextChanged += (s, e) => { if (txtSearch.Text == "") LoadData(); };
            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });

            // ── DataGridView ─────────────────────────────────────────
            dgv = new DataGridView
            {
                Location = new Point(15, 290),
                Size = new Size(820, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                }
            };
            dgv.CellClick += Dgv_CellClick;

            this.Controls.Add(pnlHeader);
            this.Controls.Add(grpForm);
            this.Controls.Add(pnlSearch);
            this.Controls.Add(dgv);
        }

        // ── CRUD Methods ─────────────────────────────────────────────

        private void LoadData()
        {
            string q = "SELECT touristID AS [ID], fullName AS [Full Name], contactNum AS [Contact No], email AS [Email], nationality AS [Nationality], dateRegistered AS [Date Registered] FROM Tourist ORDER BY touristID DESC";
            dgv.DataSource = Database.ExecuteQuery(q);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;
            string q = "INSERT INTO Tourist (fullName, contactNum, email, nationality) VALUES (@name, @contact, @email, @nat)";
            var p = new SqlParameter[] {
                new SqlParameter("@name",    txtName.Text.Trim()),
                new SqlParameter("@contact", txtContact.Text.Trim()),
                new SqlParameter("@email",   txtEmail.Text.Trim()),
                new SqlParameter("@nat",     txtNationality.Text.Trim())
            };
            Database.ExecuteNonQuery(q, p);
            MessageBox.Show("Tourist added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") { MessageBox.Show("Select a record to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ValidateFields()) return;
            string q = "UPDATE Tourist SET fullName=@name, contactNum=@contact, email=@email, nationality=@nat WHERE touristID=@id";
            var p = new SqlParameter[] {
                new SqlParameter("@name",    txtName.Text.Trim()),
                new SqlParameter("@contact", txtContact.Text.Trim()),
                new SqlParameter("@email",   txtEmail.Text.Trim()),
                new SqlParameter("@nat",     txtNationality.Text.Trim()),
                new SqlParameter("@id",      int.Parse(txtID.Text))
            };
            Database.ExecuteNonQuery(q, p);
            MessageBox.Show("Tourist updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") { MessageBox.Show("Select a record to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Are you sure you want to delete this tourist?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM Tourist WHERE touristID=@id",
                    new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
                MessageBox.Show("Tourist deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadData();
            }
        }

        private void SearchData()
        {
            string q = "SELECT touristID AS [ID], fullName AS [Full Name], contactNum AS [Contact No], email AS [Email], nationality AS [Nationality], dateRegistered AS [Date Registered] FROM Tourist WHERE fullName LIKE @s OR contactNum LIKE @s ORDER BY touristID DESC";
            dgv.DataSource = Database.ExecuteQuery(q, new[] { new SqlParameter("@s", "%" + txtSearch.Text + "%") });
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            txtID.Text          = row.Cells[0].Value.ToString();
            txtName.Text        = row.Cells[1].Value.ToString();
            txtContact.Text     = row.Cells[2].Value.ToString();
            txtEmail.Text       = row.Cells[3].Value?.ToString() ?? "";
            txtNationality.Text = row.Cells[4].Value?.ToString() ?? "";
        }

        private void ClearFields()
        {
            txtID.Text = txtName.Text = txtContact.Text = txtEmail.Text = txtNationality.Text = "";
            dgv.ClearSelection();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Full Name and Contact No. are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ── Helpers ──────────────────────────────────────────────────
        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9) });
        }

        private TextBox AddTextBox(Control parent, int x, int y, int width, bool readOnly = false)
        {
            var tb = new TextBox { Location = new Point(x, y), Size = new Size(width, 24), Font = new Font("Segoe UI", 9), ReadOnly = readOnly };
            if (readOnly) tb.BackColor = Color.FromArgb(220, 220, 220);
            parent.Controls.Add(tb);
            return tb;
        }

        private Button MakeButton(string text, Color color, Point loc)
        {
            return new Button
            {
                Text = text, Location = loc, Size = new Size(110, 32),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }
    }
}
