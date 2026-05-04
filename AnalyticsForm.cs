using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class AnalyticsForm : Form
    {
        private Panel pnlStats;
        private DataGridView dgvRatings, dgvMonthly;
        private Label lblAvg, lblTotal, lblBest, lblWorst;

        public AnalyticsForm()
        {
            InitializeComponent();
            LoadAnalytics();
        }

        private void InitializeComponent()
        {
            this.Text = "Feedback Analytics";
            this.Size = new Size(950, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 255, 252);

            // Header
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(26, 188, 156) };
            Label lblTitle = new Label { Text = "📊  Feedback Analytics Dashboard", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 12) };
            Button btnRefresh = new Button
            {
                Text = "🔄 Refresh", Location = new Point(800, 12), Size = new Size(100, 32),
                BackColor = Color.White, ForeColor = Color.FromArgb(26, 188, 156),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnRefresh.Click += (s, e) => LoadAnalytics();
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnRefresh });

            // ── KPI Cards row ────────────────────────────────────────
            pnlStats = new Panel { Location = new Point(15, 65), Size = new Size(910, 110) };

            // ── Rating Distribution ──────────────────────────────────
            GroupBox grpDist = new GroupBox { Text = "Rating Distribution", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 185), Size = new Size(440, 430) };
            dgvRatings = BuildDGV(new Point(10, 25), new Size(415, 395), Color.FromArgb(26, 188, 156));
            grpDist.Controls.Add(dgvRatings);

            // ── Monthly Summary ──────────────────────────────────────
            GroupBox grpMonthly = new GroupBox { Text = "Monthly Feedback Summary", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(470, 185), Size = new Size(465, 430) };
            dgvMonthly = BuildDGV(new Point(10, 25), new Size(440, 395), Color.FromArgb(155, 89, 182));
            grpMonthly.Controls.Add(dgvMonthly);

            this.Controls.AddRange(new Control[] { pnlHeader, pnlStats, grpDist, grpMonthly });
        }

        private void LoadAnalytics()
        {
            // ── KPI Stats ────────────────────────────────────────────
            var kpiData = Database.ExecuteQuery(@"
                SELECT
                    COUNT(*)                        AS TotalFeedback,
                    ISNULL(AVG(CAST(rating AS FLOAT)), 0) AS AvgRating,
                    ISNULL(MAX(rating), 0)          AS BestRating,
                    ISNULL(MIN(rating), 0)          AS WorstRating
                FROM Feedback");

            pnlStats.Controls.Clear();
            if (kpiData.Rows.Count > 0)
            {
                DataRow r = kpiData.Rows[0];
                double avg   = Math.Round(Convert.ToDouble(r["AvgRating"]), 2);
                int total    = Convert.ToInt32(r["TotalFeedback"]);
                int best     = Convert.ToInt32(r["BestRating"]);
                int worst    = Convert.ToInt32(r["WorstRating"]);

                AddKPICard("⭐ Avg Rating",  avg.ToString("F2") + " / 5", Color.FromArgb(241, 196, 15),  new Point(0,   0));
                AddKPICard("📝 Total Reviews", total.ToString(),           Color.FromArgb(52, 152, 219),  new Point(230, 0));
                AddKPICard("🏆 Best Rating",  best.ToString() + " ★",     Color.FromArgb(46, 204, 113),  new Point(460, 0));
                AddKPICard("⚠️ Lowest Rating", worst.ToString() + " ★",   Color.FromArgb(231, 76, 60),   new Point(690, 0));
            }

            // ── Rating Distribution ──────────────────────────────────
            var ratingDist = Database.ExecuteQuery(@"
                SELECT
                    rating                          AS [Rating],
                    COUNT(*)                        AS [Count],
                    CAST(COUNT(*) * 100.0 /
                        NULLIF((SELECT COUNT(*) FROM Feedback), 0) AS DECIMAL(5,1)) AS [Percentage %]
                FROM Feedback
                GROUP BY rating
                ORDER BY rating DESC");

            // Add visual bar column
            DataTable dtBar = ratingDist.Copy();
            dtBar.Columns.Add("Bar", typeof(string));
            foreach (DataRow row in dtBar.Rows)
            {
                int cnt = Convert.ToInt32(row["Count"]);
                int barLen = Math.Min(cnt * 3, 30);
                row["Bar"] = new string('█', barLen);
            }
            dgvRatings.DataSource = dtBar;
            if (dgvRatings.Columns.Count > 0)
            {
                dgvRatings.Columns["Rating"].Width = 60;
                dgvRatings.Columns["Count"].Width  = 60;
                dgvRatings.Columns["Percentage %"].Width = 100;
            }

            // Color rows by rating
            dgvRatings.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvRatings.Rows.Count) return;
                var cell = dgvRatings.Rows[e.RowIndex].Cells["Rating"];
                if (cell?.Value == null) return;
                int rt = Convert.ToInt32(cell.Value);
                dgvRatings.Rows[e.RowIndex].DefaultCellStyle.ForeColor =
                    rt >= 4 ? Color.DarkGreen : rt == 3 ? Color.DarkOrange : Color.DarkRed;
            };

            // ── Monthly Summary ──────────────────────────────────────
            dgvMonthly.DataSource = Database.ExecuteQuery(@"
                SELECT
                    FORMAT(dateGiven, 'MMMM yyyy')          AS [Month],
                    COUNT(*)                                 AS [Responses],
                    CAST(AVG(CAST(rating AS FLOAT)) AS DECIMAL(3,2)) AS [Avg Rating],
                    SUM(CASE WHEN rating >= 4 THEN 1 ELSE 0 END)    AS [Positive],
                    SUM(CASE WHEN rating <= 2 THEN 1 ELSE 0 END)    AS [Negative]
                FROM Feedback
                GROUP BY FORMAT(dateGiven, 'MMMM yyyy'), YEAR(dateGiven), MONTH(dateGiven)
                ORDER BY YEAR(dateGiven) DESC, MONTH(dateGiven) DESC");
        }

        private void AddKPICard(string title, string value, Color color, Point loc)
        {
            Panel card = new Panel { Location = loc, Size = new Size(215, 100), BackColor = color };

            Label lTitle = new Label
            {
                Text = title, Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = false,
                Size = new Size(215, 30), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 8)
            };
            Label lValue = new Label
            {
                Text = value, Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = false,
                Size = new Size(215, 55), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 38)
            };

            card.Controls.AddRange(new Control[] { lTitle, lValue });
            pnlStats.Controls.Add(card);
        }

        private DataGridView BuildDGV(Point loc, Size size, Color hc)
        {
            var g = new DataGridView
            {
                Location = loc, Size = size, ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9), RowHeadersVisible = false
            };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            { BackColor = hc, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 245, 245) };
            return g;
        }
    }
}
