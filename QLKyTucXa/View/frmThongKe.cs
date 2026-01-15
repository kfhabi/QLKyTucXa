using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLKyTucXa.View
{
    public class frmThongKe : Form
    {
        private Label lblTotalRooms, lblEmptyRooms, lblChartTitle;
        private Panel piePanel;
        private int _filledCount;
        private int _emptyCount;

        // layout percentage (pie panel width as fraction of client width)
        private const float PieWidthPercent = 0.70f; // increased from 52% to 70% for wider chart
        private const int LeftMargin = 12;
        private const int TopMargin = 12;

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Thong Ke";
            this.ClientSize = new Size(920, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // Summary labels (no diacritics)
            lblTotalRooms = new Label() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            lblEmptyRooms = new Label() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            // Chart title
            lblChartTitle = new Label() { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };

            // Pie chart panel
            piePanel = new Panel() { BackColor = Color.White };
            piePanel.Paint += PiePanel_Paint;

            this.Controls.AddRange(new Control[] { lblTotalRooms, lblEmptyRooms, lblChartTitle, piePanel });
            this.Load += FrmThongKe_Load;
            this.Resize += FrmThongKe_Resize;

            // initial layout
            LayoutControls();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                DataStore.EnsureInitialized();
            }
            catch
            {
                try { DataStore.Rooms ??= new DataTable(); } catch { }
            }

            UpdateStats();
        }

        private void FrmThongKe_Resize(object? sender, EventArgs e)
        {
            LayoutControls();
            piePanel.Invalidate();
        }

        private void LayoutControls()
        {
            var w = this.ClientSize.Width;
            var h = this.ClientSize.Height;

            // place labels at top left stacked
            lblTotalRooms.Location = new Point(LeftMargin, TopMargin);
            lblEmptyRooms.Location = new Point(LeftMargin, lblTotalRooms.Bottom + 6);
            lblChartTitle.Location = new Point(LeftMargin, lblEmptyRooms.Bottom + 8);

            // compute pie panel rectangle using percent width and remaining height
            int pieX = LeftMargin;
            int pieY = lblChartTitle.Bottom + 8;
            int pieWidth = Math.Max(200, (int)(this.ClientSize.Width * PieWidthPercent) - LeftMargin * 2);
            int pieHeight = Math.Max(200, this.ClientSize.Height - pieY - TopMargin);
            piePanel.Location = new Point(pieX, pieY);
            piePanel.Size = new Size(pieWidth, pieHeight);
        }

        private void UpdateStats()
        {
            var totalRooms = 0;
            try { totalRooms = DataStore.Rooms?.Rows.Count ?? 0; } catch { totalRooms = 0; }

            _emptyCount = 0;
            try
            {
                _emptyCount = DataStore.Rooms?.AsEnumerable().Count(r => string.Equals(r.Field<string>("TrangThai"), "Trong", StringComparison.OrdinalIgnoreCase)) ?? 0;
            }
            catch { _emptyCount = 0; }

            _filledCount = Math.Max(0, totalRooms - _emptyCount);

            // text without diacritics
            lblTotalRooms.Text = $"Tong so phong: {totalRooms}";
            lblEmptyRooms.Text = $"So phong trong: {_emptyCount}";

            lblChartTitle.Text = "Bieu do: Ty le lap day phong";

            piePanel.Invalidate();
        }

        private void PiePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // use relative margins inside panel
            int marginX = Math.Max(8, (int)(piePanel.Width * 0.06f));
            int marginY = Math.Max(8, (int)(piePanel.Height * 0.06f));
            var availableRect = new Rectangle(marginX, marginY, piePanel.Width - marginX * 2, piePanel.Height - marginY * 2);

            // draw a centered square inside availableRect so pie is circular and labels align
            int size = Math.Min(availableRect.Width - 80, availableRect.Height); // leave less space for legend horizontally
            if (size <= 0) size = Math.Min(availableRect.Width, availableRect.Height);
            var squareRect = new Rectangle(
                availableRect.Left + Math.Max(0, (availableRect.Width - size) / 2),
                availableRect.Top + Math.Max(0, (availableRect.Height - size) / 2),
                size,
                size);

            int total = _filledCount + _emptyCount;
            if (total == 0)
            {
                using var brush = new SolidBrush(Color.LightGray);
                g.FillEllipse(brush, squareRect);
                using var f = new Font("Segoe UI", 10);
                TextRenderer.DrawText(g, "Khong co du lieu", f, squareRect, Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            float filledAngle = (_filledCount / (float)total) * 360f;
            float emptyAngle = (_emptyCount / (float)total) * 360f;

            using var filledBrush = new SolidBrush(Color.FromArgb(70, 130, 180)); // blue-ish
            using var emptyBrush = new SolidBrush(Color.FromArgb(144, 238, 144)); // light green

            // draw pies into squareRect so they are circular
            g.FillPie(filledBrush, squareRect, 0f, filledAngle);
            g.FillPie(emptyBrush, squareRect, filledAngle, emptyAngle);

            // legend on right (no diacritics), positioned relative to squareRect
            var legendX = squareRect.Right + 8;
            var legendY = squareRect.Top + 8;
            var boxSize = 14;

            g.FillRectangle(filledBrush, legendX, legendY, boxSize, boxSize);
            g.DrawString("Da day", SystemFonts.DefaultFont, Brushes.Black, legendX + boxSize + 8, legendY - 2);

            g.FillRectangle(emptyBrush, legendX, legendY + 24, boxSize, boxSize);
            g.DrawString("Trong", SystemFonts.DefaultFont, Brushes.Black, legendX + boxSize + 8, legendY + 22);
        }
    }
}
