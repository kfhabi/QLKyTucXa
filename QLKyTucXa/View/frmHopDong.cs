using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLKyTucXa.View
{
    public partial class frmHopDong : Form
    {
        private BindingSource _bs = new BindingSource();
        private DataTable _table = new DataTable();

        public frmHopDong()
        {
            InitializeComponent();
        }

        private void frmHopDong_Load(object sender, EventArgs e)
        {
            try { DataStore.EnsureInitialized(); } catch { }

            // setup columns
            _table.Columns.Add("Id", typeof(int));
            _table.Columns.Add("MaSV", typeof(string));
            _table.Columns.Add("MaPhong", typeof(string));
            _table.Columns.Add("StartDate", typeof(DateTime));
            _table.Columns.Add("EndDate", typeof(DateTime));

            // load from DataStore.Contracts if present
            try
            {
                foreach (DataRow r in DataStore.Contracts.Rows)
                {
                    var id = r.Field<int>("Id");
                    var sv = r.Field<string>("MaSV");
                    var mp = r.Table.Columns.Contains("MaPhong") ? (r.IsNull("MaPhong") ? null : r.Field<string>("MaPhong")) : null;
                    var sd = r.Table.Columns.Contains("StartDate") ? (r.IsNull("StartDate") ? DateTime.Now.Date : r.Field<DateTime>("StartDate")) : DateTime.Now.Date;
                    var ed = r.Table.Columns.Contains("EndDate") ? (r.IsNull("EndDate") ? DateTime.Now.Date : r.Field<DateTime>("EndDate")) : DateTime.Now.Date;
                    _table.Rows.Add(id, sv, mp, sd, ed);
                }
            }
            catch { }

            _bs.DataSource = _table;
            dgvContracts.DataSource = _bs;

            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            cbMaSV.Items.Clear();
            try
            {
                foreach (DataRow r in DataStore.Students.Rows)
                {
                    cbMaSV.Items.Add(r.Field<string>("MaSV"));
                }
                if (cbMaSV.Items.Count > 0) cbMaSV.SelectedIndex = 0;
            }
            catch { }

            cbMaPhong.Items.Clear();
            try
            {
                var rooms = from r in DataStore.Rooms.AsEnumerable()
                            where string.Equals(r.Field<string>("TrangThai"), "Trong", StringComparison.OrdinalIgnoreCase)
                            select r.Field<string>("MaPhong");
                foreach (var m in rooms)
                {
                    cbMaPhong.Items.Add(m);
                }
                if (cbMaPhong.Items.Count > 0) cbMaPhong.SelectedIndex = 0;
            }
            catch { }
        }

        private void dgvContracts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvContracts.Rows[e.RowIndex];
            cbMaSV.SelectedItem = row.Cells["MaSV"].Value?.ToString();
            cbMaPhong.SelectedItem = row.Cells["MaPhong"].Value?.ToString();
            if (DateTime.TryParse(row.Cells["StartDate"].Value?.ToString(), out var dt)) dtpStartDate.Value = dt;
            if (DateTime.TryParse(row.Cells["EndDate"].Value?.ToString(), out var ed))
                dtpEndDate.Value = ed;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbMaSV.SelectedItem == null) { MessageBox.Show("Chon MaSV", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (cbMaPhong.SelectedItem == null) { MessageBox.Show("Chon MaPhong", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int id = 1;
            if (_table.Rows.Count > 0) id = _table.AsEnumerable().Max(r => r.Field<int>("Id")) + 1;

            _table.Rows.Add(id, cbMaSV.SelectedItem.ToString(), cbMaPhong.SelectedItem.ToString(), dtpStartDate.Value.Date, dtpEndDate.Value.Date);

            // update DataStore (simple append)
            try
            {
                DataStore.Contracts.Rows.Add(id, cbMaSV.SelectedItem.ToString(), cbMaPhong.SelectedItem.ToString(), dtpStartDate.Value.Date, dtpEndDate.Value.Date);
                // update room status
                var roomRow = DataStore.Rooms.AsEnumerable().FirstOrDefault(r => string.Equals(r.Field<string>("MaPhong"), cbMaPhong.SelectedItem.ToString(), StringComparison.OrdinalIgnoreCase));
                if (roomRow != null) roomRow.SetField("TrangThai", "Da day");
            }
            catch { }

            LoadComboBoxes();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count == 0) return;
            var row = dgvContracts.SelectedRows[0];
            var key = row.Cells["Id"].Value;
            var dr = _table.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id").Equals(key));
            if (dr != null)
            {
                dr.SetField("MaSV", cbMaSV.SelectedItem?.ToString());
                dr.SetField("MaPhong", cbMaPhong.SelectedItem?.ToString());
                dr.SetField("StartDate", dtpStartDate.Value.Date);
                dr.SetField("EndDate", dtpEndDate.Value.Date);
            }

            try
            {
                var dsr = DataStore.Contracts.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == (int)key);
                if (dsr != null)
                {
                    dsr.SetField("MaSV", cbMaSV.SelectedItem?.ToString());
                    dsr.SetField("MaPhong", cbMaPhong.SelectedItem?.ToString());
                    dsr.SetField("StartDate", dtpStartDate.Value.Date);
                    dsr.SetField("EndDate", dtpEndDate.Value.Date);
                }
            }
            catch { }

            LoadComboBoxes();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count == 0) return;
            var row = dgvContracts.SelectedRows[0];
            var key = (int)row.Cells["Id"].Value;
            var dr = _table.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == key);
            if (dr != null) _table.Rows.Remove(dr);

            try
            {
                var dsr = DataStore.Contracts.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == key);
                if (dsr != null) DataStore.Contracts.Rows.Remove(dsr);
            }
            catch { }

            LoadComboBoxes();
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
                    if (r["MaSV"].ToString().IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || (r["MaPhong"]?.ToString() ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        view.ImportRow(r);
                    }
                }
                _bs.DataSource = view;
            }
        }
    }
}
