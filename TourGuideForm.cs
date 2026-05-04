using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class TourGuideForm : Form
    {
        private TextBox txtID, txtName, txtContact, txtLicense;
        private CheckBox chkAvailable;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgv;
        private TextBox txtSearch;

        public TourGuideForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Tour Guide Management";
            this.Size = new Size(820, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 255, 245);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(46, 204, 113) };
            Label lblTitle = new Label { Text = "🧭  Tour Guide Management", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 12) };
            pnlHeader.Controls.Add(lblTitle);

            GroupBox grp = new GroupBox { Text = "Tour Guide Details", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 65), Size = new Size(780, 155) };

            AddLabel(grp, "Guide ID:",    15,  30); txtID      = AddTB(grp, 110, 27, 80,  true);
            AddLabel(grp, "Guide Name:", 210,  30); txtName    = AddTB(grp, 320, 27, 200);
            AddLabel(grp, "Contact No:", 540,  30); txtContact = AddTB(grp, 640, 27, 120);
            AddLabel(grp, "License No:", 15,   70); txtLicense = AddTB(grp, 110, 67, 150);

            chkAvailable = new CheckBox { Text = "Available", Location = new Point(285, 70), Font = new Font("Segoe UI", 10), Checked = true };
            grp.Controls.Add(chkAvailable);

            btnAdd    = MakeBtn("➕ Add",     Color.FromArgb(46, 204, 113), new Point(15,  115));
            btnUpdate = MakeBtn("✏️ Update",  Color.FromArgb(52, 152, 219), new Point(130, 115));
            btnDelete = MakeBtn("🗑 Delete",  Color.FromArgb(231, 76, 60),  new Point(245, 115));
            btnClear  = MakeBtn("🔄 Clear",   Color.FromArgb(149, 165, 166),new Point(360, 115));

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();
            grp.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // Search
            Label lblS = new Label { Text = "Search:", Location = new Point(15, 232), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(80, 228), Size = new Size(200, 26), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += (s, e) => { if (txtSearch.Text == "") LoadData(); else SearchData(); };

            dgv = BuildDGV(new Point(15, 265), new Size(780, 265), Color.FromArgb(46, 204, 113));
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { pnlHeader, grp, lblS, txtSearch, dgv });
        }

        private void LoadData()
        {
            dgv.DataSource = Database.ExecuteQuery(
                "SELECT guideID AS [ID], guideName AS [Name], contactNum AS [Contact No], licenseNo AS [License No], CASE isAvailable WHEN 1 THEN 'Yes' ELSE 'No' END AS [Available] FROM TourGuide ORDER BY guideID DESC");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!Validate2()) return;
            Database.ExecuteNonQuery(
                "INSERT INTO TourGuide (guideName, contactNum, licenseNo, isAvailable) VALUES (@n, @c, @l, @a)",
                new[] { new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@c", txtContact.Text.Trim()),
                        new SqlParameter("@l", txtLicense.Text.Trim()), new SqlParameter("@a", chkAvailable.Checked ? 1 : 0) });
            MessageBox.Show("Tour Guide added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || !Validate2()) return;
            Database.ExecuteNonQuery(
                "UPDATE TourGuide SET guideName=@n, contactNum=@c, licenseNo=@l, isAvailable=@a WHERE guideID=@id",
                new[] { new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@c", txtContact.Text.Trim()),
                        new SqlParameter("@l", txtLicense.Text.Trim()), new SqlParameter("@a", chkAvailable.Checked ? 1 : 0),
                        new SqlParameter("@id", int.Parse(txtID.Text)) });
            MessageBox.Show("Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            if (MessageBox.Show("Delete this guide?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM TourGuide WHERE guideID=@id", new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
                ClearFields(); LoadData();
            }
        }

        private void SearchData()
        {
            dgv.DataSource = Database.ExecuteQuery(
                "SELECT guideID AS [ID], guideName AS [Name], contactNum AS [Contact No], licenseNo AS [License No], CASE isAvailable WHEN 1 THEN 'Yes' ELSE 'No' END AS [Available] FROM TourGuide WHERE guideName LIKE @s OR licenseNo LIKE @s",
                new[] { new SqlParameter("@s", "%" + txtSearch.Text + "%") });
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            txtID.Text      = row.Cells[0].Value.ToString();
            txtName.Text    = row.Cells[1].Value.ToString();
            txtContact.Text = row.Cells[2].Value.ToString();
            txtLicense.Text = row.Cells[3].Value.ToString();
            chkAvailable.Checked = row.Cells[4].Value.ToString() == "Yes";
        }

        private void ClearFields() { txtID.Text = txtName.Text = txtContact.Text = txtLicense.Text = ""; chkAvailable.Checked = true; }
        private bool Validate2()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtLicense.Text))
            { MessageBox.Show("Name and License No are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void AddLabel(Control p, string t, int x, int y) => p.Controls.Add(new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9) });
        private TextBox AddTB(Control p, int x, int y, int w, bool ro = false) { var tb = new TextBox { Location = new Point(x, y), Size = new Size(w, 24), Font = new Font("Segoe UI", 9), ReadOnly = ro }; if (ro) tb.BackColor = Color.Silver; p.Controls.Add(tb); return tb; }
        private Button MakeBtn(string t, Color c, Point loc) => new Button { Text = t, Location = loc, Size = new Size(110, 32), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        private DataGridView BuildDGV(Point loc, Size size, Color headerColor)
        {
            var g = new DataGridView { Location = loc, Size = size, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9) };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = headerColor, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            return g;
        }
    }
}
