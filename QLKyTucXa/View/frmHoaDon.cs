using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLKyTucXa.View
{
    public partial class frmHoaDon : Form
    {
        private BindingSource _bs = new BindingSource();
        private DataTable _table = new DataTable();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            try { DataStore.EnsureInitialized(); } catch { }

            // Columns: MaPhong, Month, Year, Electricity, Water, Paid
            _table.Columns.Add("MaPhong", typeof(string));
            _table.Columns.Add("Month", typeof(int));
            _table.Columns.Add("Year", typeof(int));
            _table.Columns.Add("Electricity", typeof(decimal));
            _table.Columns.Add("Water", typeof(decimal));
            _table.Columns.Add("Paid", typeof(bool));

            try
            {
                foreach (DataRow r in DataStore.Payments.Rows)
                {
                    var maPhong = r.Table.Columns.Contains("MaPhong") && !r.IsNull("MaPhong") ? r.Field<string>("MaPhong") : null;
                    if (string.IsNullOrEmpty(maPhong)) continue; // skip student-based rows

                    var month = r.Table.Columns.Contains("Month") ? r.Field<int>("Month") : DateTime.Now.Month;
                    var year = r.Table.Columns.Contains("Year") ? r.Field<int>("Year") : DateTime.Now.Year;
                    var ele = r.Table.Columns.Contains("Electricity") && !r.IsNull("Electricity") ? r.Field<decimal>("Electricity") : 0m;
                    var water = r.Table.Columns.Contains("Water") && !r.IsNull("Water") ? r.Field<decimal>("Water") : 0m;
                    var paid = r.Table.Columns.Contains("Paid") && !r.IsNull("Paid") ? r.Field<bool>("Paid") : false;

                    _table.Rows.Add(maPhong, month, year, ele, water, paid);
                }
            }
            catch { }

            _bs.DataSource = _table;
            dgvPayments.DataSource = _bs;

            // set nicer headers if columns available
            try
            {
                dgvPayments.Columns[0].HeaderText = "MaPhong";
                dgvPayments.Columns[1].HeaderText = "Month";
                dgvPayments.Columns[2].HeaderText = "Year";
                dgvPayments.Columns[3].HeaderText = "Electricity";
                dgvPayments.Columns[4].HeaderText = "Water";
                dgvPayments.Columns[5].HeaderText = "Paid";
            }
            catch { }

            LoadComboBox();
        }

        private void LoadComboBox()
        {
            cbMaPhong.Items.Clear();
            try
            {
                foreach (DataRow r in DataStore.Rooms.Rows)
                {
                    cbMaPhong.Items.Add(r.Field<string>("MaPhong"));
                }
                if (cbMaPhong.Items.Count > 0) cbMaPhong.SelectedIndex = 0;
            }
            catch { }

            nudMonth.Value = DateTime.Now.Month;
            nudYear.Value = DateTime.Now.Year;
        }

        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPayments.Rows[e.RowIndex];
            var maPhong = row.Cells["MaPhong"].Value?.ToString();

            if (!string.IsNullOrEmpty(maPhong) && cbMaPhong.Items.Contains(maPhong)) cbMaPhong.SelectedItem = maPhong;

            nudMonth.Value = Convert.ToDecimal(row.Cells["Month"].Value);
            nudYear.Value = Convert.ToDecimal(row.Cells["Year"].Value);
            nudElectricity.Value = Convert.ToDecimal(row.Cells["Electricity"].Value);
            nudWater.Value = Convert.ToDecimal(row.Cells["Water"].Value);
            chkPaid.Checked = Convert.ToBoolean(row.Cells["Paid"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbMaPhong.SelectedItem == null) { MessageBox.Show("Chon MaPhong", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var maPhong = cbMaPhong.SelectedItem.ToString();
            var month = (int)nudMonth.Value;
            var year = (int)nudYear.Value;
            var ele = nudElectricity.Value;
            var water = nudWater.Value;
            var paid = chkPaid.Checked;

            _table.Rows.Add(maPhong, month, year, ele, water, paid);
            try
            {
                DataStore.Payments.Rows.Add(DBNull.Value, month, year, paid, maPhong, ele, water);
            }
            catch { }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0) return;
            var row = dgvPayments.SelectedRows[0];
            var keyMaPhong = row.Cells["MaPhong"].Value?.ToString();
            var keyMonth = Convert.ToInt32(row.Cells["Month"].Value);
            var keyYear = Convert.ToInt32(row.Cells["Year"].Value);

            var dr = _table.AsEnumerable().FirstOrDefault(r => (r.Field<string>("MaPhong") ?? string.Empty) == keyMaPhong && r.Field<int>("Month") == keyMonth && r.Field<int>("Year") == keyYear);
            if (dr != null)
            {
                // update values from controls
                dr.SetField("MaPhong", cbMaPhong.SelectedItem?.ToString());
                dr.SetField("Month", (int)nudMonth.Value);
                dr.SetField("Year", (int)nudYear.Value);
                dr.SetField("Electricity", nudElectricity.Value);
                dr.SetField("Water", nudWater.Value);
                dr.SetField("Paid", chkPaid.Checked);
            }

            try
            {
                var dsr = DataStore.Payments.AsEnumerable().FirstOrDefault(r => (r.Table.Columns.Contains("MaPhong") && !r.IsNull("MaPhong") ? r.Field<string>("MaPhong") : string.Empty) == keyMaPhong && r.Field<int>("Month") == keyMonth && r.Field<int>("Year") == keyYear);
                if (dsr != null)
                {
                    dsr.SetField("MaPhong", cbMaPhong.SelectedItem == null ? (object)DBNull.Value : cbMaPhong.SelectedItem.ToString());
                    dsr.SetField("Month", (int)nudMonth.Value);
                    dsr.SetField("Year", (int)nudYear.Value);
                    dsr.SetField("Electricity", nudElectricity.Value);
                    dsr.SetField("Water", nudWater.Value);
                    dsr.SetField("Paid", chkPaid.Checked);
                }
            }
            catch { }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0) return;
            var row = dgvPayments.SelectedRows[0];
            var keyMaPhong = row.Cells["MaPhong"].Value?.ToString();
            var keyMonth = Convert.ToInt32(row.Cells["Month"].Value);
            var keyYear = Convert.ToInt32(row.Cells["Year"].Value);

            var dr = _table.AsEnumerable().FirstOrDefault(r => (r.Field<string>("MaPhong") ?? string.Empty) == keyMaPhong && r.Field<int>("Month") == keyMonth && r.Field<int>("Year") == keyYear);
            if (dr != null) _table.Rows.Remove(dr);

            try
            {
                var dsr = DataStore.Payments.AsEnumerable().FirstOrDefault(r => (r.Table.Columns.Contains("MaPhong") && !r.IsNull("MaPhong") ? r.Field<string>("MaPhong") : string.Empty) == keyMaPhong && r.Field<int>("Month") == keyMonth && r.Field<int>("Year") == keyYear);
                if (dsr != null) DataStore.Payments.Rows.Remove(dsr);
            }
            catch { }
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
                    var maPhong = r["MaPhong"]?.ToString() ?? string.Empty;
                    if (maPhong.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        view.ImportRow(r);
                    }
                }
                _bs.DataSource = view;
            }
        }
    }
}
