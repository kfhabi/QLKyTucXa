using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLKyTucXa.View
{
    public partial class frmSinhVien : Form
    {
        private BindingSource _bs = new BindingSource();
        private DataTable _table = new DataTable();

        public frmSinhVien()
        {
            InitializeComponent();
        }

        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            _table.Columns.Add("MaSV", typeof(string));
            _table.Columns.Add("HoTen", typeof(string));
            _table.Columns.Add("NgaySinh", typeof(DateTime));
            _table.Columns.Add("QueQuan", typeof(string));
            _table.Columns.Add("CCCD", typeof(string));

            // sample
            _table.Rows.Add("SV001", "Nguyen Van A", new DateTime(2000,1,1), "Hai Phong", "123456789");
            _table.Rows.Add("SV002", "Tran Thi B", new DateTime(2001,2,2), "Ha Noi", "987654321");

            _bs.DataSource = _table;
            dgvStudents.DataSource = _bs;
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvStudents.Rows[e.RowIndex];
            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            if (DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out var dt))
                dtpNgaySinh.Value = dt;
            txtQueQuan.Text = row.Cells["QueQuan"].Value?.ToString();
            txtCCCD.Text = row.Cells["CCCD"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("MaSV required", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exists = _table.AsEnumerable().Any(r => string.Equals(r.Field<string>("MaSV"), txtMaSV.Text, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                MessageBox.Show("MaSV already exists", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _table.Rows.Add(txtMaSV.Text.Trim(), txtHoTen.Text.Trim(), dtpNgaySinh.Value.Date, txtQueQuan.Text.Trim(), txtCCCD.Text.Trim());
            ClearInputs();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0) return;
            var row = dgvStudents.SelectedRows[0];
            var key = row.Cells["MaSV"].Value?.ToString();
            var dr = _table.AsEnumerable().FirstOrDefault(r => string.Equals(r.Field<string>("MaSV"), key, StringComparison.OrdinalIgnoreCase));
            if (dr != null)
            {
                dr.SetField("HoTen", txtHoTen.Text.Trim());
                dr.SetField("NgaySinh", dtpNgaySinh.Value.Date);
                dr.SetField("QueQuan", txtQueQuan.Text.Trim());
                dr.SetField("CCCD", txtCCCD.Text.Trim());
            }
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0) return;
            var row = dgvStudents.SelectedRows[0];
            var key = row.Cells["MaSV"].Value?.ToString();
            var dr = _table.AsEnumerable().FirstOrDefault(r => string.Equals(r.Field<string>("MaSV"), key, StringComparison.OrdinalIgnoreCase));
            if (dr != null) _table.Rows.Remove(dr);
            ClearInputs();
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
                    if (r["MaSV"].ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || r["HoTen"].ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        view.ImportRow(r);
                    }
                }
                _bs.DataSource = view;
            }
        }

        private void ClearInputs()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Now.Date;
            txtQueQuan.Clear();
            txtCCCD.Clear();
            txtSearch.Clear();
        }
    }
}
