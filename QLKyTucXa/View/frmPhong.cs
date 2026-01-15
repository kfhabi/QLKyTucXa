using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLKyTucXa.View
{
    public partial class frmPhong : Form
    {
        private BindingSource _bs = new BindingSource();
        private DataTable _table = new DataTable();

        public frmPhong()
        {
            InitializeComponent();
        }

        private void frmPhong_Load(object sender, EventArgs e)
        {
            // Setup DataTable columns
            _table.Columns.Add("MaPhong", typeof(string));
            _table.Columns.Add("TenPhong", typeof(string));
            _table.Columns.Add("LoaiPhong", typeof(string));
            _table.Columns.Add("GiaPhong", typeof(decimal));
            _table.Columns.Add("SucChua", typeof(int));
            _table.Columns.Add("SoLuongDangO", typeof(int));
            _table.Columns.Add("TrangThai", typeof(string));

            // Sample data
            _table.Rows.Add("P001", "Phong 1", "Don", 150000m, 2, 0, "Trong");
            _table.Rows.Add("P002", "Phong 2", "Doi", 250000m, 2, 2, "Da day");
            _table.Rows.Add("P003", "Phong 3", "VIP", 500000m, 3, 1, "Trong");

            _bs.DataSource = _table;
            dgvRooms.DataSource = _bs;

            cbTrangThai.SelectedIndex = 0;
            cbLoaiPhong.SelectedIndex = 0;
            nudSucChua.Value = 1;
            nudSoLuongDangO.Value = 0;
            ColorRows();
        }

        private void ColorRows()
        {
            foreach (DataGridViewRow row in dgvRooms.Rows)
            {
                var status = row.Cells["TrangThai"].Value?.ToString();
                if (string.Equals(status, "Trong", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (string.Equals(status, "Da day", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvRooms.Rows[e.RowIndex];
                txtMaPhong.Text = row.Cells["MaPhong"].Value?.ToString();
                txtTenPhong.Text = row.Cells["TenPhong"].Value?.ToString();
                cbLoaiPhong.SelectedItem = row.Cells["LoaiPhong"].Value?.ToString();
                txtGiaPhong.Text = row.Cells["GiaPhong"].Value?.ToString();
                nudSucChua.Value = Convert.ToDecimal(row.Cells["SucChua"].Value);
                nudSoLuongDangO.Value = Convert.ToDecimal(row.Cells["SoLuongDangO"].Value);
                var st = row.Cells["TrangThai"].Value?.ToString();
                cbTrangThai.SelectedItem = st;
            }
        }

        private void dgvRooms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ColorRows();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show("Ma phong required", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent duplicate
            var exists = _table.AsEnumerable().Any(r => string.Equals(r.Field<string>("MaPhong"), txtMaPhong.Text, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                MessageBox.Show("Ma phong already exists", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal gia = 0m;
            decimal.TryParse(txtGiaPhong.Text.Trim(), out gia);

            _table.Rows.Add(
                txtMaPhong.Text.Trim(),
                txtTenPhong.Text.Trim(),
                cbLoaiPhong.SelectedItem?.ToString() ?? "Don",
                gia,
                (int)nudSucChua.Value,
                (int)nudSoLuongDangO.Value,
                cbTrangThai.SelectedItem?.ToString() ?? "Trong"
            );

            ClearInputs();
            ColorRows();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0) return;
            var row = dgvRooms.SelectedRows[0];
            var key = row.Cells["MaPhong"].Value?.ToString();
            var dr = _table.AsEnumerable().FirstOrDefault(r => string.Equals(r.Field<string>("MaPhong"), key, StringComparison.OrdinalIgnoreCase));
            if (dr != null)
            {
                decimal gia = 0m;
                decimal.TryParse(txtGiaPhong.Text.Trim(), out gia);

                dr.SetField("TenPhong", txtTenPhong.Text.Trim());
                dr.SetField("LoaiPhong", cbLoaiPhong.SelectedItem?.ToString() ?? "Don");
                dr.SetField("GiaPhong", gia);
                dr.SetField("SucChua", (int)nudSucChua.Value);
                dr.SetField("SoLuongDangO", (int)nudSoLuongDangO.Value);
                dr.SetField("TrangThai", cbTrangThai.SelectedItem?.ToString() ?? "Trong");
            }
            ClearInputs();
            ColorRows();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0) return;
            var row = dgvRooms.SelectedRows[0];
            var key = row.Cells["MaPhong"].Value?.ToString();
            var dr = _table.AsEnumerable().FirstOrDefault(r => string.Equals(r.Field<string>("MaPhong"), key, StringComparison.OrdinalIgnoreCase));
            if (dr != null)
            {
                _table.Rows.Remove(dr);
            }
            ClearInputs();
            ColorRows();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                _bs.DataSource = _table;
            }
            else
            {
                var view = _table.Clone();
                foreach (DataRow r in _table.Rows)
                {
                    if (r["MaPhong"].ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || r["TenPhong"].ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        view.ImportRow(r);
                    }
                }
                _bs.DataSource = view;
            }
            ColorRows();
        }

        private void ClearInputs()
        {
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            cbLoaiPhong.SelectedIndex = 0;
            txtGiaPhong.Clear();
            nudSucChua.Value = 1;
            nudSoLuongDangO.Value = 0;
            cbTrangThai.SelectedIndex = 0;
            txtSearch.Clear();
        }
    }
}
