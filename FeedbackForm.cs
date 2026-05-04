using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class FeedbackForm : Form
    {
        private TextBox txtID, txtComments;
        private ComboBox cmbTourist, cmbBooking;
        private NumericUpDown nudRating;
        private Label lblStars;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgv;

        public FeedbackForm()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Feedback Management";
            this.Size = new Size(860, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(250, 245, 255);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(155, 89, 182) };
            Label lblTitle = new Label { Text = "⭐  Feedback Management", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 12) };
            pnlHeader.Controls.Add(lblTitle);

            GroupBox grp = new GroupBox { Text = "Feedback Details", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 65), Size = new Size(820, 230) };

            // Row 1
            AddLabel(grp, "Feedback ID:", 15, 30);
            txtID = new TextBox { Location = new Point(115, 27), Size = new Size(70, 24), Font = new Font("Segoe UI", 9), ReadOnly = true, BackColor = Color.Silver };
            grp.Controls.Add(txtID);

            AddLabel(grp, "Tourist:", 210, 30);
            cmbTourist = new ComboBox { Location = new Point(285, 27), Size = new Size(220, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbTourist);

            AddLabel(grp, "Booking Ref:", 525, 30);
            cmbBooking = new ComboBox { Location = new Point(625, 27), Size = new Size(180, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbBooking);

            // Rating
            AddLabel(grp, "Rating (1-5):", 15, 75);
            nudRating = new NumericUpDown
            {
                Location = new Point(115, 72), Size = new Size(55, 28), Font = new Font("Segoe UI", 10),
                Minimum = 1, Maximum = 5, Value = 5
            };
            nudRating.ValueChanged += (s, e) => UpdateStars();
            grp.Controls.Add(nudRating);

            lblStars = new Label { Text = "★★★★★", Location = new Point(185, 73), AutoSize = true, Font = new Font("Segoe UI", 14), ForeColor = Color.Gold };
            grp.Controls.Add(lblStars);

            // Comments
            AddLabel(grp, "Comments:", 15, 115);
            txtComments = new TextBox
            {
                Location = new Point(115, 112), Size = new Size(690, 70),
                Multiline = true, Font = new Font("Segoe UI", 9), ScrollBars = ScrollBars.Vertical
            };
            grp.Controls.Add(txtComments);

            // Buttons
            btnAdd    = MakeBtn("➕ Add",    Color.FromArgb(46, 204, 113),   new Point(15,  193));
            btnUpdate = MakeBtn("✏️ Update", Color.FromArgb(155, 89, 182),   new Point(130, 193));
            btnDelete = MakeBtn("🗑 Delete", Color.FromArgb(231, 76, 60),    new Point(245, 193));
            btnClear  = MakeBtn("🔄 Clear",  Color.FromArgb(149, 165, 166),  new Point(360, 193));

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();
            grp.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            dgv = BuildDGV(new Point(15, 310), new Size(820, 275), Color.FromArgb(155, 89, 182));
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { pnlHeader, grp, dgv });
        }

        private void UpdateStars()
        {
            int v = (int)nudRating.Value;
            lblStars.Text = new string('★', v) + new string('☆', 5 - v);
            lblStars.ForeColor = v >= 4 ? Color.Gold : v == 3 ? Color.Orange : Color.OrangeRed;
        }

        private void LoadCombos()
        {
            cmbTourist.DataSource    = Database.ExecuteQuery("SELECT touristID, fullName FROM Tourist ORDER BY fullName");
            cmbTourist.DisplayMember = "fullName"; cmbTourist.ValueMember = "touristID";

            cmbBooking.DataSource    = Database.ExecuteQuery("SELECT bookingID, CONCAT('BK-', bookingID, ' (', CONVERT(varchar, bookingDate, 23), ')') AS bookRef FROM Booking ORDER BY bookingID DESC");
            cmbBooking.DisplayMember = "bookRef"; cmbBooking.ValueMember = "bookingID";
        }

        private void LoadData()
        {
            string q = @"SELECT f.feedbackID AS [ID], t.fullName AS [Tourist],
                         f.rating AS [Rating], f.comments AS [Comments], f.dateGiven AS [Date Given]
                         FROM Feedback f
                         JOIN Tourist t ON f.touristID = t.touristID
                         ORDER BY f.feedbackID DESC";
            dgv.DataSource = Database.ExecuteQuery(q);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbTourist.SelectedValue == null) { MessageBox.Show("Select a tourist.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Database.ExecuteNonQuery(
                "INSERT INTO Feedback (touristID, bookingID, rating, comments) VALUES (@t, @b, @r, @c)",
                new[] {
                    new SqlParameter("@t", cmbTourist.SelectedValue),
                    new SqlParameter("@b", cmbBooking.SelectedValue ?? (object)DBNull.Value),
                    new SqlParameter("@r", (int)nudRating.Value),
                    new SqlParameter("@c", txtComments.Text.Trim())
                });
            MessageBox.Show("Feedback saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            Database.ExecuteNonQuery(
                "UPDATE Feedback SET touristID=@t, bookingID=@b, rating=@r, comments=@c WHERE feedbackID=@id",
                new[] {
                    new SqlParameter("@t",  cmbTourist.SelectedValue),
                    new SqlParameter("@b",  cmbBooking.SelectedValue ?? (object)DBNull.Value),
                    new SqlParameter("@r",  (int)nudRating.Value),
                    new SqlParameter("@c",  txtComments.Text.Trim()),
                    new SqlParameter("@id", int.Parse(txtID.Text))
                });
            MessageBox.Show("Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            if (MessageBox.Show("Delete this feedback?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM Feedback WHERE feedbackID=@id", new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
                ClearFields(); LoadData();
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            txtID.Text = row.Cells[0].Value.ToString();
            var dt = Database.ExecuteQuery("SELECT * FROM Feedback WHERE feedbackID=@id", new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                cmbTourist.SelectedValue = r["touristID"];
                cmbBooking.SelectedValue = r["bookingID"] == DBNull.Value ? null : r["bookingID"];
                nudRating.Value          = Convert.ToDecimal(r["rating"]);
                txtComments.Text         = r["comments"].ToString();
                UpdateStars();
            }
        }

        private void ClearFields()
        {
            txtID.Text = ""; txtComments.Text = "";
            nudRating.Value = 5; UpdateStars();
            if (cmbTourist.Items.Count > 0) cmbTourist.SelectedIndex = 0;
        }

        private void AddLabel(Control p, string t, int x, int y) => p.Controls.Add(new Label { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9) });
        private Button MakeBtn(string t, Color c, Point loc) => new Button { Text = t, Location = loc, Size = new Size(110, 32), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        private DataGridView BuildDGV(Point loc, Size size, Color hc)
        {
            var g = new DataGridView { Location = loc, Size = size, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9) };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = hc, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            return g;
        }
    }
}
