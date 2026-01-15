using System;
using System.Drawing;
using System.Windows.Forms;
using QLKyTucXa.View;

namespace QLKyTucXa
{
    public class frmMain : Form
    {
        public Panel pnlContent;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem heThongToolStripMenuItem;
        private ToolStripMenuItem dangXuatToolStripMenuItem;
        private Panel leftPanel;
        private Button btnQLPhong, btnSV, btnHopDong, btnHoaDon, btnThongKe;

        public frmMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form
            this.Text = "Quan ly Ky tuc xa";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1200, 700);

            // MenuStrip (Top Bar)
            menuStrip1 = new MenuStrip();
            heThongToolStripMenuItem = new ToolStripMenuItem("He thong");
            dangXuatToolStripMenuItem = new ToolStripMenuItem("Dang xuat");
            dangXuatToolStripMenuItem.Click += DangXuatToolStripMenuItem_Click;
            menuStrip1.Items.AddRange(new ToolStripItem[] { heThongToolStripMenuItem, dangXuatToolStripMenuItem });
            menuStrip1.Dock = DockStyle.Top;

            // Left sidebar panel
            leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 200;
            leftPanel.BackColor = Color.FromArgb(45, 45, 48); // dark-ish

            // Sidebar buttons
            btnQLPhong = CreateSidebarButton("Quan ly Phong");
            btnQLPhong.Click += BtnQLPhong_Click;
            btnSV = CreateSidebarButton("Sinh Vien");
            btnSV.Click += BtnSV_Click;
            btnHopDong = CreateSidebarButton("Hop Dong");
            btnHopDong.Click += BtnHopDong_Click;
            btnHoaDon = CreateSidebarButton("Hoa Don");
            btnHoaDon.Click += BtnHoaDon_Click;
            btnThongKe = CreateSidebarButton("Thong Ke");
            btnThongKe.Click += BtnThongKe_Click;

            // Add buttons to leftPanel (top to bottom)
            leftPanel.Controls.AddRange(new Control[] { btnThongKe, btnHoaDon, btnHopDong, btnSV, btnQLPhong });

            // Content panel
            pnlContent = new Panel();
            pnlContent.Name = "pnlContent";
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.White;

            // Add controls to form
            this.Controls.Add(pnlContent);
            this.Controls.Add(leftPanel);
            this.Controls.Add(menuStrip1);
            this.MainMenuStrip = menuStrip1;
        }

        private Button CreateSidebarButton(string text)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 60;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            btn.Padding = new Padding(16, 0, 0, 0);
            return btn;
        }

        // Helper to open a form inside pnlContent
        private void OpenFormInPanel(Form child)
        {
            pnlContent.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void BtnQLPhong_Click(object sender, EventArgs e)
        {
            // Open existing frmPhong form inside the content panel
            var f = new frmPhong();
            OpenFormInPanel(f);
        }

        private void BtnSV_Click(object sender, EventArgs e)
        {
            // Open frmSinhVien inside the content panel
            var f = new frmSinhVien();
            OpenFormInPanel(f);
        }

        private void BtnHopDong_Click(object sender, EventArgs e)
        {
            // Open frmHopDong inside the content panel
            var f = new frmHopDong();
            OpenFormInPanel(f);
        }

        private void BtnHoaDon_Click(object sender, EventArgs e)
        {
            // Open frmHoaDon inside the content panel
            var f = new frmHoaDon();
            OpenFormInPanel(f);
        }

        private void BtnThongKe_Click(object sender, EventArgs e)
        {
            // Open frmThongKe inside the content panel
            var f = new frmThongKe();
            OpenFormInPanel(f);
        }

        private void ShowPlaceholder(string title)
        {
            pnlContent.Controls.Clear();
            var lbl = new Label();
            lbl.Text = title;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            pnlContent.Controls.Add(lbl);
        }

        private void DangXuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Simple logout action - close the application. Replace with real logout logic if needed.
            Application.Exit();
        }
    }
}
