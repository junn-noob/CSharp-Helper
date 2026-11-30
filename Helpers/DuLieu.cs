using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Helpers
{
    public static class DuLieu
    {
        public static string ChuoiKetNoi = @"Server=(localdb)\MSSQLLocalDB;Database=TenCSDL;Trusted_Connection=True;";
        public static string SqlGoc = "";
        public static string[] TieuDeCot = new string[0];

        public static void KetNoi(string tenCSDL, string mayChu = @"(localdb)\MSSQLLocalDB")
            => ChuoiKetNoi = $"Server={mayChu};Database={tenCSDL};Trusted_Connection=True;";

        public static DataTable LayBang(string sql, params SqlParameter[] thamSo)
        {
            using (var da = new SqlDataAdapter(sql, ChuoiKetNoi))
            {
                if (thamSo != null && thamSo.Length > 0) da.SelectCommand.Parameters.AddRange(thamSo);
                var bang = new DataTable();
                da.Fill(bang);
                return bang;
            }
        }

        public static int ThucThi(string sql, params SqlParameter[] thamSo)
        {
            using (var kn = new SqlConnection(ChuoiKetNoi))
            using (var lenh = new SqlCommand(sql, kn))
            {
                if (thamSo != null && thamSo.Length > 0) lenh.Parameters.AddRange(thamSo);
                kn.Open();
                return lenh.ExecuteNonQuery();
            }
        }

        public static SqlParameter ThamSo(string ten, object giaTri)
            => new SqlParameter(ten, giaTri ?? DBNull.Value);

        public static decimal Tinh(DataTable bang, string ham, string tenCot, string dieuKien = "")
        {
            if (bang == null || bang.Rows.Count == 0) return 0m;
            object kq = bang.Compute($"{ham}([{tenCot}])", dieuKien);
            return kq == DBNull.Value ? 0m : Convert.ToDecimal(kq);
        }

        public static void ThemCot(DataTable bang, string tenCot, Type kieu, Func<DataRow, object> tinhGiaTri, int viTri = -1)
        {
            if (bang == null) return;
            if (!bang.Columns.Contains(tenCot))
                bang.Columns.Add(tenCot, kieu);

            int idx = viTri >= 0 ? viTri
                : (TieuDeCot.Length > 0 && bang.Columns.Count >= TieuDeCot.Length ? TieuDeCot.Length - 1 : -1);
            if (idx >= 0 && idx < bang.Columns.Count)
                bang.Columns[tenCot].SetOrdinal(idx);

            foreach (DataRow dong in bang.Rows)
                dong[tenCot] = tinhGiaTri(dong) ?? DBNull.Value;
        }

        public static void DoCombo(ComboBox cbo, string sql, bool coTatCa = false)
        {
            DataTable bang = LayBang(sql);
            if (bang.Columns.Count < 2) return;
            if (coTatCa)
            {
                DataRow dong = bang.NewRow();
                dong[0] = bang.Columns[0].DataType == typeof(string) ? (object)"" : DBNull.Value;
                dong[1] = "Tất cả";
                bang.Rows.InsertAt(dong, 0);
            }

            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.DisplayMember = bang.Columns[1].ColumnName;
            cbo.ValueMember = bang.Columns[0].ColumnName;
            cbo.DataSource = bang;
            if (bang.Rows.Count > 0) cbo.SelectedIndex = 0;
        }

        public static void DoCombo(ComboBox cbo, params object[] cacMuc)
        {
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.DataSource = null;
            cbo.Items.Clear();
            cbo.Items.AddRange(cacMuc);
            if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        public static void DoLuoi(DataGridView dgv, DataTable bang, params string[] tieuDeCot)
        {
            string[] tieuDe = (tieuDeCot != null && tieuDeCot.Length > 0) ? tieuDeCot : TieuDeCot;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DataSource = bang;
            if (bang == null) return;

            for (int i = 0; i < dgv.Columns.Count && i < bang.Columns.Count; i++)
            {
                if (tieuDe != null && tieuDe.Length > 0 && i >= tieuDe.Length)
                {
                    dgv.Columns[i].Visible = false;
                    continue;
                }
                if (tieuDe != null && i < tieuDe.Length)
                    dgv.Columns[i].HeaderText = tieuDe[i];

                Type kieu = bang.Columns[i].DataType;
                if (kieu == typeof(DateTime))
                {
                    dgv.Columns[i].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                else if (kieu == typeof(decimal) || kieu == typeof(int) || kieu == typeof(long))
                {
                    dgv.Columns[i].DefaultCellStyle.Format = "N0";
                    dgv.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kieu == typeof(double) || kieu == typeof(float))
                {
                    dgv.Columns[i].DefaultCellStyle.Format = "0.##";
                    dgv.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        public static DataRowView DongChon(DataGridView dgv)
            => dgv.SelectedRows.Count > 0 ? dgv.SelectedRows[0].DataBoundItem as DataRowView : null;

        public static void ChonRadio(object giaTri, RadioButton rdo1, RadioButton rdo2, object giaTri1 = null)
        {
            bool chon1 = giaTri1 == null
                ? giaTri != null && giaTri != DBNull.Value && Convert.ToBoolean(giaTri)
                : string.Equals(giaTri?.ToString(), giaTri1.ToString(), StringComparison.OrdinalIgnoreCase);
            rdo1.Checked = chon1;
            rdo2.Checked = !chon1;
        }

        public static void DatNgay(DateTimePicker dtp, object giaTri)
        {
            bool co = giaTri != null && giaTri != DBNull.Value;
            if (dtp.ShowCheckBox) dtp.Checked = co;
            if (co) dtp.Value = Convert.ToDateTime(giaTri);
        }

        public static object LayNgay(DateTimePicker dtp)
            => !dtp.ShowCheckBox || dtp.Checked ? (object)dtp.Value.Date : null;

        public static void XoaTrang(Control vungNhap, DataGridView dgv, TextBox txtMa = null, params Control[] macDinhBat)
        {
            if (dgv != null) { dgv.ClearSelection(); dgv.CurrentCell = null; }
            DonControl(vungNhap);
            if (macDinhBat != null)
            {
                foreach (Control c in macDinhBat)
                {
                    if (c is RadioButton rdo) rdo.Checked = true;
                    else if (c is CheckBox chk) chk.Checked = true;
                }
            }
            if (txtMa != null) { txtMa.ReadOnly = false; txtMa.Focus(); }
        }

        private static void DonControl(Control cha)
        {
            foreach (Control c in cha.Controls)
            {
                if (c is TextBox tb) tb.Clear();
                else if (c is ComboBox cbo && cbo.Items.Count > 0) cbo.SelectedIndex = 0;
                else if (c is DateTimePicker dtp) { dtp.Value = DateTime.Today; if (dtp.ShowCheckBox) dtp.Checked = false; }
                else if (c is CheckBox chk) chk.Checked = false;
                else if (c is RadioButton rdo) rdo.Checked = false;
                else if (c.HasChildren) DonControl(c);
            }
        }
    }
}
