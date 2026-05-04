using System;
using System.Drawing;
using System.Windows.Forms;

namespace WhaleSharkSystem
{
    public class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Smart Tourism System – Oslob Whale Shark Watching";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(10, 60, 100);

            // ── Header Panel ─────────────────────────────────────────
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(0, 40, 80)
            };

            Label lblTitle = new Label
            {
                Text = "🐳  Smart Tourism System",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 15)
            };

            Label lblSub = new Label
            {
                Text = "Oslob Whale Shark Watching with Feedback Analytics",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.LightSkyBlue,
                AutoSize = true,
                Location = new Point(35, 58)
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);

            // ── Center Card Panel ─────────────────────────────────────
            Panel pnlCards = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 30, 40, 30)
            };

            // Card data: label, emoji, color, click action
            var cards = new (string Label, string Emoji, Color Color, Action Click)[]
            {
                ("Tourist",    "👤", Color.FromArgb(52, 152, 219),  () => OpenForm(new TouristForm())),
                ("Tour Guide", "🧭", Color.FromArgb(46, 204, 113),  () => OpenForm(new TourGuideForm())),
                ("Booking",    "📅", Color.FromArgb(230, 126, 34),  () => OpenForm(new BookingForm())),
                ("Feedback",   "⭐", Color.FromArgb(155, 89, 182),  () => OpenForm(new FeedbackForm())),
                ("Analytics",  "📊", Color.FromArgb(26, 188, 156),  () => OpenForm(new AnalyticsForm())),
            };

            int x = 40, y = 50;
            foreach (var c in cards)
            {
                var card = CreateCard(c.Label, c.Emoji, c.Color, c.Click);
                card.Location = new Point(x, y);
                pnlCards.Controls.Add(card);
                x += 170;
                if (x > 750) { x = 40; y += 180; }
            }

            // ── Footer ───────────────────────────────────────────────
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                BackColor = Color.FromArgb(0, 30, 60)
            };
            Label lblFooter = new Label
            {
                Text = "© 2025 Oslob Smart Tourism System  |  WhaleSharkDB",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 8)
            };
            pnlFooter.Controls.Add(lblFooter);

            this.Controls.Add(pnlCards);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlFooter);
        }

        private Panel CreateCard(string label, string emoji, Color color, Action onClick)
        {
            Panel card = new Panel
            {
                Size = new Size(150, 150),
                BackColor = color,
                Cursor = Cursors.Hand
            };

            // Rounded feel via border
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(80, Color.White), 2), 1, 1, card.Width - 3, card.Height - 3);
            };

            Label lEmoji = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI Emoji", 30),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(150, 70),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 15)
            };

            Label lText = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(150, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 90)
            };

            card.Controls.Add(lEmoji);
            card.Controls.Add(lText);

            // Hover effect
            card.MouseEnter += (s, e) => card.BackColor = ControlPaint.Light(color, 0.15f);
            lEmoji.MouseEnter += (s, e) => card.BackColor = ControlPaint.Light(color, 0.15f);
            lText.MouseEnter += (s, e) => card.BackColor = ControlPaint.Light(color, 0.15f);
            card.MouseLeave += (s, e) => card.BackColor = color;
            lEmoji.MouseLeave += (s, e) => card.BackColor = color;
            lText.MouseLeave += (s, e) => card.BackColor = color;

            card.Click += (s, e) => onClick();
            lEmoji.Click += (s, e) => onClick();
            lText.Click += (s, e) => onClick();

            return card;
        }

        private void OpenForm(Form form)
        {
            form.MdiParent = null;
            form.ShowDialog();
        }
    }
}
