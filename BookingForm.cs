using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class BookingForm : Form
    {
        private TextBox txtID;
        private ComboBox cmbTourist, cmbGuide, cmbSlot, cmbStatus;
        private DateTimePicker dtpDate;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgv;

        public BookingForm()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Booking Management";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(255, 248, 240);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(230, 126, 34) };
            Label lblTitle = new Label { Text = "📅  Booking Management", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 12) };
            pnlHeader.Controls.Add(lblTitle);

            GroupBox grp = new GroupBox { Text = "Booking Details", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 65), Size = new Size(860, 190) };

            AddLabel(grp, "Booking ID:", 15, 30);
            txtID = new TextBox { Location = new Point(110, 27), Size = new Size(80, 24), Font = new Font("Segoe UI", 9), ReadOnly = true, BackColor = Color.Silver };
            grp.Controls.Add(txtID);

            AddLabel(grp, "Tourist:", 15, 65);
            cmbTourist = new ComboBox { Location = new Point(110, 62), Size = new Size(220, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbTourist);

            AddLabel(grp, "Tour Guide:", 350, 65);
            cmbGuide = new ComboBox { Location = new Point(455, 62), Size = new Size(200, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbGuide);

            AddLabel(grp, "Booking Date:", 15, 105);
            dtpDate = new DateTimePicker { Location = new Point(120, 102), Size = new Size(160, 24), Font = new Font("Segoe UI", 9), Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpDate);

            AddLabel(grp, "Time Slot:", 300, 105);
            cmbSlot = new ComboBox { Location = new Point(385, 102), Size = new Size(130, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSlot.Items.AddRange(new[] { "06:00 AM", "07:00 AM", "08:00 AM", "09:00 AM", "10:00 AM", "11:00 AM" });
            grp.Controls.Add(cmbSlot);

            AddLabel(grp, "Status:", 540, 105);
            cmbStatus = new ComboBox { Location = new Point(605, 102), Size = new Size(130, 24), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Pending", "Confirmed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;
            grp.Controls.Add(cmbStatus);

            // Buttons
            btnAdd    = MakeBtn("➕ Add",    Color.FromArgb(46, 204, 113),   new Point(15,  148));
            btnUpdate = MakeBtn("✏️ Update", Color.FromArgb(52, 152, 219),   new Point(130, 148));
            btnDelete = MakeBtn("🗑 Delete", Color.FromArgb(231, 76, 60),    new Point(245, 148));
            btnClear  = MakeBtn("🔄 Clear",  Color.FromArgb(149, 165, 166),  new Point(360, 148));

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();
            grp.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            dgv = BuildDGV(new Point(15, 270), new Size(860, 300), Color.FromArgb(230, 126, 34));
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { pnlHeader, grp, dgv });
        }

        private void LoadCombos()
        {
            var tourists = Database.ExecuteQuery("SELECT touristID, fullName FROM Tourist ORDER BY fullName");
            cmbTourist.DataSource = tourists;
            cmbTourist.DisplayMember = "fullName";
            cmbTourist.ValueMember = "touristID";

            var guides = Database.ExecuteQuery("SELECT guideID, guideName FROM TourGuide WHERE isAvailable=1 ORDER BY guideName");
            cmbGuide.DataSource = guides;
            cmbGuide.DisplayMember = "guideName";
            cmbGuide.ValueMember = "guideID";
        }

        private void LoadData()
        {
            string q = @"SELECT b.bookingID AS [ID], t.fullName AS [Tourist], g.guideName AS [Guide],
                         b.bookingDate AS [Date], b.timeSlot AS [Slot], b.status AS [Status], b.dateCreated AS [Created]
                         FROM Booking b
                         JOIN Tourist t ON b.touristID = t.touristID
                         LEFT JOIN TourGuide g ON b.guideID = g.guideID
                         ORDER BY b.bookingID DESC";
            dgv.DataSource = Database.ExecuteQuery(q);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbTourist.SelectedValue == null || cmbSlot.SelectedItem == null)
            { MessageBox.Show("Please select Tourist and Time Slot.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            Database.ExecuteNonQuery(
                "INSERT INTO Booking (touristID, guideID, bookingDate, timeSlot, status) VALUES (@t, @g, @d, @s, @st)",
                new[] {
                    new SqlParameter("@t",  cmbTourist.SelectedValue),
                    new SqlParameter("@g",  cmbGuide.SelectedValue ?? (object)DBNull.Value),
                    new SqlParameter("@d",  dtpDate.Value.Date),
                    new SqlParameter("@s",  cmbSlot.SelectedItem.ToString()),
                    new SqlParameter("@st", cmbStatus.SelectedItem.ToString())
                });
            MessageBox.Show("Booking added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            Database.ExecuteNonQuery(
                "UPDATE Booking SET touristID=@t, guideID=@g, bookingDate=@d, timeSlot=@s, status=@st WHERE bookingID=@id",
                new[] {
                    new SqlParameter("@t",  cmbTourist.SelectedValue),
                    new SqlParameter("@g",  cmbGuide.SelectedValue ?? (object)DBNull.Value),
                    new SqlParameter("@d",  dtpDate.Value.Date),
                    new SqlParameter("@s",  cmbSlot.SelectedItem?.ToString() ?? ""),
                    new SqlParameter("@st", cmbStatus.SelectedItem?.ToString() ?? "Pending"),
                    new SqlParameter("@id", int.Parse(txtID.Text))
                });
            MessageBox.Show("Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            if (MessageBox.Show("Delete booking?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Database.ExecuteNonQuery("DELETE FROM Booking WHERE bookingID=@id", new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
                ClearFields(); LoadData();
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            txtID.Text = row.Cells[0].Value.ToString();
            // Set combos and date from DB
            string q = "SELECT touristID, guideID, bookingDate, timeSlot, status FROM Booking WHERE bookingID=@id";
            var dt = Database.ExecuteQuery(q, new[] { new SqlParameter("@id", int.Parse(txtID.Text)) });
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                cmbTourist.SelectedValue = r["touristID"];
                cmbGuide.SelectedValue   = r["guideID"] == DBNull.Value ? null : r["guideID"];
                dtpDate.Value            = Convert.ToDateTime(r["bookingDate"]);
                cmbSlot.SelectedItem     = r["timeSlot"].ToString();
                cmbStatus.SelectedItem   = r["status"].ToString();
            }
        }

        private void ClearFields()
        {
            txtID.Text = "";
            if (cmbTourist.Items.Count > 0) cmbTourist.SelectedIndex = 0;
            if (cmbGuide.Items.Count > 0) cmbGuide.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            cmbSlot.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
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
