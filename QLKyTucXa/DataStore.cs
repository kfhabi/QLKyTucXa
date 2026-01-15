using System;
using System.Data;

namespace QLKyTucXa
{
    // Simple in-memory DataStore to allow forms to run in a standalone manner.
    // The real application may use a database; this stub provides DataTables
    // with the columns expected by frmThongKe.
    public static class DataStore
    {
        public static DataTable Rooms;
        public static DataTable Students;
        public static DataTable Payments;
        public static DataTable Contracts;

        private static bool _initialized = false;

        public static void EnsureInitialized()
        {
            if (_initialized) return;

            // Rooms: MaPhong, TrangThai
            Rooms = new DataTable("Rooms");
            Rooms.Columns.Add("MaPhong", typeof(string));
            Rooms.Columns.Add("TrangThai", typeof(string));

            // Students: MaSV, HoTen
            Students = new DataTable("Students");
            Students.Columns.Add("MaSV", typeof(string));
            Students.Columns.Add("HoTen", typeof(string));

            // Payments: MaSV (optional), Month, Year, Paid, MaPhong, Electricity, Water
            Payments = new DataTable("Payments");
            Payments.Columns.Add("MaSV", typeof(string));
            Payments.Columns.Add("Month", typeof(int));
            Payments.Columns.Add("Year", typeof(int));
            Payments.Columns.Add("Paid", typeof(bool));
            Payments.Columns.Add("MaPhong", typeof(string));
            Payments.Columns.Add("Electricity", typeof(decimal));
            Payments.Columns.Add("Water", typeof(decimal));

            // Contracts: Id, MaSV, MaPhong, StartDate, EndDate
            Contracts = new DataTable("Contracts");
            Contracts.Columns.Add("Id", typeof(int));
            Contracts.Columns.Add("MaSV", typeof(string));
            Contracts.Columns.Add("MaPhong", typeof(string));
            Contracts.Columns.Add("StartDate", typeof(DateTime));
            Contracts.Columns.Add("EndDate", typeof(DateTime));

            // Add some sample data for development/demo if tables are empty
            Rooms.Rows.Add("P001", "Trong");
            Rooms.Rows.Add("P002", "Da day");
            Rooms.Rows.Add("P003", "Trong");

            Students.Rows.Add("SV001", "Nguyen Van A");
            Students.Rows.Add("SV002", "Tran Thi B");
            Students.Rows.Add("SV003", "Le Van C");

            // Current month payments: mark SV001 paid, SV002 unpaid, SV003 paid
            var m = DateTime.Now.Month;
            var y = DateTime.Now.Year;
            // keep legacy student-based payments (no room) and add room-based examples
            Payments.Rows.Add("SV001", m, y, true, DBNull.Value, 0m, 0m);
            Payments.Rows.Add("SV002", m, y, false, DBNull.Value, 0m, 0m);
            Payments.Rows.Add("SV003", m, y, true, DBNull.Value, 0m, 0m);

            // sample room-based payment entries
            Payments.Rows.Add(DBNull.Value, m, y, false, "P001", 120.50m, 35.20m);
            Payments.Rows.Add(DBNull.Value, m, y, true, "P002", 200.00m, 50.00m);

            // Sample contracts - MaPhong may be null if not assigned
            Contracts.Rows.Add(1, "SV001", DBNull.Value, DateTime.Now.Date, DateTime.Now.Date.AddMonths(6));
            Contracts.Rows.Add(2, "SV002", "P002", DateTime.Now.Date, DateTime.Now.Date.AddMonths(12));
            Contracts.Rows.Add(3, "SV003", DBNull.Value, DateTime.Now.Date, DateTime.Now.Date.AddMonths(3));

            _initialized = true;
        }
    }
}
