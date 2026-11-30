using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Helpers
{
    public partial class frmBaoCao : Form
    {
        private readonly string _tepRdlc, _tenDataSet, _rdlcXml;
        private readonly DataTable _duLieu;
        private readonly ReportParameter[] _thamSo;

        public frmBaoCao(string tepRdlc, string tenDataSet, DataTable duLieu, string dieuKienLoc)
            : this(tepRdlc, tenDataSet, duLieu, new[] { new ReportParameter("pDieuKienLoc", dieuKienLoc ?? "") }) { }

        public frmBaoCao(string tepRdlc, string tenDataSet, DataTable duLieu, ReportParameter[] thamSo)
        {
            InitializeComponent();
            _tepRdlc = tepRdlc;
            _tenDataSet = tenDataSet;
            _duLieu = duLieu;
            _thamSo = thamSo ?? new ReportParameter[0];
        }

        private frmBaoCao(string rdlcXml, string tenDataSet, DataTable duLieu)
        {
            InitializeComponent();
            _rdlcXml = rdlcXml;
            _tenDataSet = tenDataSet;
            _duLieu = duLieu;
            _thamSo = new ReportParameter[0];
        }

        // Mở tệp .rdlc tự thiết kế (1 tham số pDieuKienLoc)
        public static void Mo(string tepRdlc, string tenDataSet, DataTable duLieu, string dieuKienLoc, IWin32Window chu = null)
        {
            if (KiemTra.BaoLoi(duLieu == null || duLieu.Rows.Count == 0, "Không có dữ liệu để xuất báo cáo")) return;
            using (var f = new frmBaoCao(tepRdlc, tenDataSet, duLieu, dieuKienLoc))
                f.ShowDialog(chu);
        }

        // Mở tệp .rdlc tự thiết kế với mảng tham số tùy ý
        public static void Mo(string tepRdlc, string tenDataSet, DataTable duLieu, ReportParameter[] thamSo, IWin32Window chu = null)
        {
            if (KiemTra.BaoLoi(duLieu == null || duLieu.Rows.Count == 0, "Không có dữ liệu để xuất báo cáo")) return;
            using (var f = new frmBaoCao(tepRdlc, tenDataSet, duLieu, thamSo))
                f.ShowDialog(chu);
        }

        // Báo cáo tự động theo số cột bất kỳ (<= 5 cột tự A4 đứng, >= 6 cột tự A4 ngang), tương thích tongCot4
        public static void MoMau(string tenDonVi, string tieuDe, string dieuKienLoc, DataTable nguon,
            string nhanNhom, string cotNhom, string[] tieuDeCot, string[] tenCot,
            IWin32Window chu = null, bool tongCot4 = false)
        {
            if (KiemTra.BaoLoi(nguon == null || nguon.Rows.Count == 0, "Không có dữ liệu để xuất báo cáo")) return;
            string[] cot = LayDanhSachCot(nguon, tieuDeCot, tenCot);
            var cotTong = new List<string>();
            if (tongCot4 && cot.Length >= 2 && LaCotSo(nguon, cot[cot.Length - 2])) cotTong.Add(cot[cot.Length - 2]);
            if (cot.Length >= 1 && LaCotSo(nguon, cot[cot.Length - 1])) cotTong.Add(cot[cot.Length - 1]);
            MoMau(tenDonVi, tieuDe, dieuKienLoc, nguon, nhanNhom, cotNhom, tieuDeCot, cot, chu, cotTong.ToArray());
        }

        // Báo cáo linh hoạt số cột (3, 4, 5, 6, 8, 10... cột) và chọn danh sách cột cộng tổng tùy ý
        public static void MoMau(string tenDonVi, string tieuDe, string dieuKienLoc, DataTable nguon,
            string nhanNhom, string cotNhom, string[] tieuDeCot, string[] tenCot,
            IWin32Window chu, params string[] cotTong)
        {
            if (KiemTra.BaoLoi(nguon == null || nguon.Rows.Count == 0, "Không có dữ liệu để xuất báo cáo")) return;
            string[] cot = LayDanhSachCot(nguon, tieuDeCot, tenCot);
            if (KiemTra.BaoLoi(cot.Length == 0, "Không có cột dữ liệu để hiển thị báo cáo")) return;
            DataTable ds = TaoBangDong(nguon, cotNhom, cot);
            string xml = TaoRdlcDong(tenDonVi, tieuDe, dieuKienLoc, nguon, nhanNhom, cotNhom, tieuDeCot, cot, cotTong);
            using (var f = new frmBaoCao(xml, "dsMauChung", ds))
                f.ShowDialog(chu);
        }

        public static DataTable TaoBangMauChung(DataTable nguon, string cotNhom, string[] ten5Cot)
            => TaoBangDong(nguon, cotNhom, ten5Cot);

        private static string[] LayDanhSachCot(DataTable nguon, string[] tieuDeCot, string[] tenCot)
        {
            if (tenCot != null && tenCot.Length > 0) return tenCot;
            int n = tieuDeCot != null && tieuDeCot.Length > 0
                ? Math.Min(tieuDeCot.Length, nguon.Columns.Count)
                : nguon.Columns.Count;
            return Enumerable.Range(0, n).Select(i => nguon.Columns[i].ColumnName).ToArray();
        }

        private static DataTable TaoBangDong(DataTable nguon, string cotNhom, string[] tenCot)
        {
            foreach (string c in tenCot)
                if (!nguon.Columns.Contains(c))
                    throw new ArgumentException($"Không tìm thấy cột '{c}' trong dữ liệu báo cáo.");

            var ds = new DataTable();
            ds.Columns.Add("Nhom", typeof(string));
            for (int i = 0; i < tenCot.Length; i++)
                ds.Columns.Add("C" + i, ChuanHoaKieu(nguon.Columns[tenCot[i]].DataType));

            bool coNhom = !string.IsNullOrEmpty(cotNhom) && nguon.Columns.Contains(cotNhom);
            foreach (DataRow d in nguon.Rows)
            {
                var row = new object[tenCot.Length + 1];
                row[0] = coNhom ? d[cotNhom]?.ToString() ?? "" : "";
                for (int i = 0; i < tenCot.Length; i++)
                {
                    object val = d[tenCot[i]];
                    Type kieu = ds.Columns["C" + i].DataType;
                    if (val == null || val == DBNull.Value) row[i + 1] = DBNull.Value;
                    else if (kieu == typeof(decimal)) row[i + 1] = Convert.ToDecimal(val);
                    else if (kieu == typeof(double)) row[i + 1] = Convert.ToDouble(val);
                    else if (kieu == typeof(DateTime)) row[i + 1] = Convert.ToDateTime(val);
                    else if (nguon.Columns[tenCot[i]].DataType == typeof(bool))
                        row[i + 1] = Convert.ToBoolean(val) ? "Có" : "Không";
                    else row[i + 1] = val.ToString();
                }
                ds.Rows.Add(row);
            }
            return ds;
        }

        private static Type ChuanHoaKieu(Type t)
        {
            if (t == typeof(decimal) || t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte))
                return typeof(decimal);
            if (t == typeof(double) || t == typeof(float)) return typeof(double);
            if (t == typeof(DateTime)) return typeof(DateTime);
            return typeof(string);
        }

        private static bool LaCotSo(DataTable dt, string col)
        {
            if (dt == null || string.IsNullOrEmpty(col) || !dt.Columns.Contains(col)) return false;
            Type t = dt.Columns[col].DataType;
            return t == typeof(decimal) || t == typeof(double) || t == typeof(float) || t == typeof(int) || t == typeof(long);
        }

        public static string TaoRdlcDong(string tenDonVi, string tieuDe, string dieuKienLoc, DataTable nguon,
            string nhanNhom, string cotNhom, string[] tieuDeCot, string[] tenCot, string[] cotTong)
        {
            tieuDeCot = tieuDeCot ?? new string[0];
            bool ngang = tenCot.Length >= 6;
            double pageW = ngang ? 29.7 : 21.0, pageH = ngang ? 21.0 : 29.7;
            double marginX = ngang ? 1.0 : 1.2, marginY = 1.2;
            double usable = pageW - 2 * marginX;
            double sttW = ngang ? 1.05 : 1.2;

            double[] widths = TinhDoRongCot(nguon, tieuDeCot, tenCot, usable - sttW);
            var tongSet = new HashSet<string>(cotTong ?? new string[0], StringComparer.OrdinalIgnoreCase);
            bool coDongTong = tenCot.Any(c => tongSet.Contains(c) && LaCotSo(nguon, c));
            bool coNhom = !string.IsNullOrEmpty(cotNhom) && nguon.Columns.Contains(cotNhom);

            string Lit(string s) => SecurityElement.Escape("=\"" + (s ?? "").Replace("\"", "\"\"") + "\"");
            string Cm(double v) => v.ToString("0.##", CultureInfo.InvariantCulture) + "cm";

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<Report xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition\" xmlns:rd=\"http://schemas.microsoft.com/SQLServer/reporting/reportdesigner\">");
            sb.AppendLine("  <DataSources><DataSource Name=\"dsNguonChung\"><ConnectionProperties><DataProvider>System.Data.DataSet</DataProvider><ConnectString>/* Local Connection */</ConnectString></ConnectionProperties><rd:DataSourceID>99999999-9999-9999-9999-999999999999</rd:DataSourceID></DataSource></DataSources>");
            sb.AppendLine("  <DataSets><DataSet Name=\"dsMauChung\"><Query><DataSourceName>dsNguonChung</DataSourceName><CommandText>/* Local Query */</CommandText></Query><Fields>");
            sb.AppendLine("    <Field Name=\"Nhom\"><DataField>Nhom</DataField><rd:TypeName>System.String</rd:TypeName></Field>");
            for (int i = 0; i < tenCot.Length; i++)
            {
                Type t = ChuanHoaKieu(nguon.Columns[tenCot[i]].DataType);
                sb.AppendLine($"    <Field Name=\"C{i}\"><DataField>C{i}</DataField><rd:TypeName>{t.FullName}</rd:TypeName></Field>");
            }
            sb.AppendLine("  </Fields></DataSet></DataSets>");
            sb.AppendLine("  <Body><ReportItems>");
            double leftW = Math.Round(usable * 0.62, 2);
            sb.AppendLine($"    <Textbox Name=\"txtDonVi\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>{Lit(tenDonVi)}</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>12pt</FontSize><FontWeight>Bold</FontWeight></Style></TextRun></TextRuns><Style><TextAlign>Left</TextAlign></Style></Paragraph></Paragraphs><Top>0cm</Top><Left>0cm</Left><Height>0.65cm</Height><Width>{Cm(leftW)}</Width></Textbox>");
            sb.AppendLine($"    <Textbox Name=\"txtNgayLap\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=\"Ngày lập: \" &amp; Format(Now(), \"dd/MM/yyyy\")</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>10.5pt</FontSize><FontStyle>Italic</FontStyle></Style></TextRun></TextRuns><Style><TextAlign>Right</TextAlign></Style></Paragraph></Paragraphs><Top>0cm</Top><Left>{Cm(leftW)}</Left><Height>0.65cm</Height><Width>{Cm(usable - leftW)}</Width></Textbox>");
            sb.AppendLine($"    <Textbox Name=\"txtTieuDe\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>{Lit(tieuDe)}</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>16pt</FontSize><FontWeight>Bold</FontWeight></Style></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><Top>0.85cm</Top><Left>0cm</Left><Height>0.85cm</Height><Width>{Cm(usable)}</Width></Textbox>");
            string dkText = "Điều kiện lọc: " + (string.IsNullOrEmpty(dieuKienLoc) ? "Tất cả" : dieuKienLoc);
            sb.AppendLine($"    <Textbox Name=\"txtDieuKien\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>{Lit(dkText)}</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>10.5pt</FontSize><FontStyle>Italic</FontStyle></Style></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><Top>1.75cm</Top><Left>0cm</Left><Height>0.6cm</Height><Width>{Cm(usable)}</Width></Textbox>");

            string fontPt = tenCot.Length >= 9 ? "9.5pt" : (tenCot.Length >= 7 ? "10pt" : "11pt");
            sb.AppendLine("    <Tablix Name=\"tblMauChung\"><TablixBody><TablixColumns>");
            sb.AppendLine($"      <TablixColumn><Width>{Cm(sttW)}</Width></TablixColumn>");
            foreach (double w in widths) sb.AppendLine($"      <TablixColumn><Width>{Cm(w)}</Width></TablixColumn>");
            sb.AppendLine("    </TablixColumns><TablixRows>");

            sb.AppendLine("      <TablixRow><Height>0.75cm</Height><TablixCells>");
            sb.AppendLine(Cell("h0", "STT", fontPt, "Center", bold: true, bg: "#DBE5F1"));
            for (int i = 0; i < tenCot.Length; i++)
                sb.AppendLine(Cell("h" + (i + 1), Lit(i < tieuDeCot.Length ? tieuDeCot[i] : tenCot[i]), fontPt, "Center", bold: true, bg: "#DBE5F1"));
            sb.AppendLine("      </TablixCells></TablixRow>");

            if (coNhom)
            {
                sb.AppendLine("      <TablixRow><Height>0.7cm</Height><TablixCells>");
                string nh = SecurityElement.Escape((nhanNhom ?? "").Replace("\"", "\"\""));
                string exprNhom = $"=\"{nh}: \" &amp; Fields!Nhom.Value &amp; \"  (\" &amp; CountRows() &amp; \" bản ghi)\"";
                sb.AppendLine($"        <TablixCell><CellContents><Textbox Name=\"txtNhom\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>{exprNhom}</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>{fontPt}</FontSize><FontWeight>Bold</FontWeight></Style></TextRun></TextRuns><Style><TextAlign>Left</TextAlign></Style></Paragraph></Paragraphs><Style><Border><Style>Solid</Style></Border><BackgroundColor>#F2F2F2</BackgroundColor><PaddingLeft>4pt</PaddingLeft><VerticalAlign>Middle</VerticalAlign></Style></Textbox><ColSpan>{tenCot.Length + 1}</ColSpan></CellContents></TablixCell>");
                for (int i = 0; i < tenCot.Length; i++) sb.Append("<TablixCell />");
                sb.AppendLine("</TablixCells></TablixRow>");
            }

            sb.AppendLine("      <TablixRow><Height>0.7cm</Height><TablixCells>");
            sb.AppendLine(Cell("d0", "=RowNumber(Nothing)", fontPt, "Center"));
            for (int i = 0; i < tenCot.Length; i++)
            {
                Type t = ChuanHoaKieu(nguon.Columns[tenCot[i]].DataType);
                string align = (t == typeof(decimal) || t == typeof(double)) ? "Right" : (t == typeof(DateTime) ? "Center" : "Left");
                string fmt = t == typeof(DateTime) ? "dd/MM/yyyy" : (t == typeof(decimal) ? "#,##0" : (t == typeof(double) ? "0.##" : null));
                sb.AppendLine(Cell("d" + (i + 1), $"=Fields!C{i}.Value", fontPt, align, fmt: fmt));
            }
            sb.AppendLine("      </TablixCells></TablixRow>");

            if (coDongTong)
            {
                sb.AppendLine("      <TablixRow><Height>0.75cm</Height><TablixCells>");
                sb.AppendLine(Cell("t0", "", fontPt, "Center", bg: "#FFF2CC"));
                for (int i = 0; i < tenCot.Length; i++)
                {
                    Type t = ChuanHoaKieu(nguon.Columns[tenCot[i]].DataType);
                    bool tinhTong = tongSet.Contains(tenCot[i]) && (t == typeof(decimal) || t == typeof(double));
                    string val = tinhTong ? $"=Sum(Fields!C{i}.Value)" : (i == 0 ? "TỔNG CỘNG" : "");
                    string fmt = tinhTong ? (t == typeof(decimal) ? "#,##0" : "0.##") : null;
                    string align = tinhTong ? "Right" : "Left";
                    sb.AppendLine(Cell("t" + (i + 1), val, fontPt, align, bold: tinhTong || i == 0, bg: "#FFF2CC", fmt: fmt));
                }
                sb.AppendLine("      </TablixCells></TablixRow>");
            }

            sb.AppendLine("    </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers>");
            for (int i = 0; i <= tenCot.Length; i++) sb.Append("<TablixMember />");
            sb.AppendLine("</TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers>");
            sb.AppendLine("      <TablixMember><KeepWithGroup>After</KeepWithGroup><RepeatOnNewPage>true</RepeatOnNewPage></TablixMember>");
            if (coNhom)
            {
                sb.AppendLine("      <TablixMember><Group Name=\"grpNhom\"><GroupExpressions><GroupExpression>=Fields!Nhom.Value</GroupExpression></GroupExpressions></Group><SortExpressions><SortExpression><Value>=Fields!Nhom.Value</Value></SortExpression></SortExpressions><TablixMembers>");
                sb.AppendLine("        <TablixMember><KeepWithGroup>After</KeepWithGroup></TablixMember>");
                sb.AppendLine("        <TablixMember><Group Name=\"Details\" /></TablixMember>");
                sb.AppendLine("      </TablixMembers></TablixMember>");
            }
            else
            {
                sb.AppendLine("      <TablixMember><Group Name=\"Details\" /></TablixMember>");
            }
            if (coDongTong) sb.AppendLine("      <TablixMember><KeepWithGroup>Before</KeepWithGroup></TablixMember>");
            sb.AppendLine("    </TablixMembers></TablixRowHierarchy>");
            double tblH = 0.75 + (coNhom ? 0.7 : 0) + 0.7 + (coDongTong ? 0.75 : 0);
            sb.AppendLine($"    <DataSetName>dsMauChung</DataSetName><Top>2.55cm</Top><Left>0cm</Left><Height>{Cm(tblH)}</Height><Width>{Cm(usable)}</Width></Tablix>");

            double kyLeft = Math.Round(usable - 6.6, 2);
            double kyTop = Math.Round(2.55 + tblH + 0.55, 2);
            sb.AppendLine($"    <Textbox Name=\"txtNguoiKy\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=\"Người lập biểu\" &amp; vbCrLf &amp; \"(Ký, ghi rõ họ tên)\"</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>11pt</FontSize><FontWeight>Bold</FontWeight></Style></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><Top>{Cm(kyTop)}</Top><Left>{Cm(kyLeft)}</Left><Height>1.4cm</Height><Width>6.6cm</Width></Textbox>");
            sb.AppendLine($"  </ReportItems><Height>{Cm(kyTop + 1.8)}</Height></Body>");
            sb.AppendLine($"  <Width>{Cm(usable)}</Width>");
            sb.AppendLine($"  <Page><PageFooter><Height>0.7cm</Height><PrintOnFirstPage>true</PrintOnFirstPage><PrintOnLastPage>true</PrintOnLastPage><ReportItems><Textbox Name=\"txtFooter\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>=\"Trang \" &amp; Globals!PageNumber &amp; \"/\" &amp; Globals!TotalPages</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>10pt</FontSize><FontStyle>Italic</FontStyle></Style></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><Top>0.1cm</Top><Left>0cm</Left><Height>0.55cm</Height><Width>{Cm(usable)}</Width></Textbox></ReportItems></PageFooter>");
            sb.AppendLine($"  <PageHeight>{Cm(pageH)}</PageHeight><PageWidth>{Cm(pageW)}</PageWidth><LeftMargin>{Cm(marginX)}</LeftMargin><RightMargin>{Cm(marginX)}</RightMargin><TopMargin>{Cm(marginY)}</TopMargin><BottomMargin>{Cm(marginY)}</BottomMargin></Page>");
            sb.AppendLine("  <Language>vi-VN</Language><rd:ReportUnitType>Cm</rd:ReportUnitType><rd:ReportID>99999999-8888-7777-6666-555555555555</rd:ReportID>");
            sb.AppendLine("</Report>");
            return sb.ToString();
        }

        private static string Cell(string name, string val, string fontPt, string align, bool bold = false, string bg = null, string fmt = null)
        {
            string b = bold ? "<FontWeight>Bold</FontWeight>" : "";
            string f = fmt != null ? $"<Format>{fmt}</Format>" : "";
            string g = bg != null ? $"<BackgroundColor>{bg}</BackgroundColor>" : "";
            string pad = align == "Left" ? "<PaddingLeft>3pt</PaddingLeft>" : (align == "Right" ? "<PaddingRight>3pt</PaddingRight>" : "");
            return $"        <TablixCell><CellContents><Textbox Name=\"{name}\"><CanGrow>true</CanGrow><Paragraphs><Paragraph><TextRuns><TextRun><Value>{val}</Value><Style><FontFamily>Times New Roman</FontFamily><FontSize>{fontPt}</FontSize>{b}{f}</Style></TextRun></TextRuns><Style><TextAlign>{align}</TextAlign></Style></Paragraph></Paragraphs><Style><Border><Style>Solid</Style></Border>{g}{pad}<VerticalAlign>Middle</VerticalAlign></Style></Textbox></CellContents></TablixCell>";
        }

        private static double[] TinhDoRongCot(DataTable nguon, string[] tieuDe, string[] tenCot, double tongRong)
        {
            var w = new double[tenCot.Length];
            for (int i = 0; i < tenCot.Length; i++)
            {
                string td = (tieuDe != null && i < tieuDe.Length && tieuDe[i] != null) ? tieuDe[i] : tenCot[i];
                Type t = ChuanHoaKieu(nguon.Columns[tenCot[i]].DataType);
                if (t == typeof(DateTime)) w[i] = 2.1;
                else if (t == typeof(decimal) || t == typeof(double)) w[i] = td.Length <= 8 ? 1.8 : 2.5;
                else if (i == 0) w[i] = 1.9;
                else w[i] = td.Contains("Tên") || td.Contains("Họ") || td.Contains("độc") || td.Contains("Khách") ? 3.8 : 2.6;
            }
            double sum = w.Sum();
            double daDung = 0;
            for (int i = 0; i < w.Length - 1; i++)
            {
                w[i] = Math.Round(w[i] * tongRong / sum, 2);
                daDung += w[i];
            }
            w[w.Length - 1] = Math.Round(tongRong - daDung, 2);
            return w;
        }

        private static string TimTepRdlc(string tepRdlc)
        {
            string goc = AppDomain.CurrentDomain.BaseDirectory;
            foreach (string duongDan in new[] { Path.Combine(goc, tepRdlc), Path.Combine(goc, "Helpers", tepRdlc) })
                if (File.Exists(duongDan)) return duongDan;
            return Path.Combine(goc, tepRdlc);
        }

        private static string LayThongBaoGoc(Exception ex)
        {
            while (ex?.InnerException != null) ex = ex.InnerException;
            return ex?.Message ?? "Không xác định";
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.LocalReport.DataSources.Clear();
                if (_rdlcXml != null)
                {
                    using (var sr = new StringReader(_rdlcXml))
                        reportViewer1.LocalReport.LoadReportDefinition(sr);
                }
                else
                {
                    string duongDan = TimTepRdlc(_tepRdlc);
                    if (!File.Exists(duongDan))
                    {
                        MessageBox.Show($"Không tìm thấy tệp '{_tepRdlc}'. Hãy chỉnh Build Action = Content và Copy to Output Directory = Copy if newer.",
                            "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    reportViewer1.LocalReport.ReportPath = duongDan;
                }
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource(_tenDataSet, _duLieu));
                if (_thamSo.Length > 0) reportViewer1.LocalReport.SetParameters(_thamSo);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở báo cáo: " + LayThongBaoGoc(ex), "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatPDF_Click(object sender, EventArgs e) => XuatTep("PDF", "PDF (*.pdf)|*.pdf", "BaoCao.pdf");
        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatTep("EXCELOPENXML", "Excel (*.xlsx)|*.xlsx", "BaoCao.xlsx");
        private void btnXuatWord_Click(object sender, EventArgs e) => XuatTep("WORDOPENXML", "Word (*.docx)|*.docx", "BaoCao.docx");

        private void reportViewer1_ReportExport(object sender, ReportExportEventArgs e)
        {
            if (!string.Equals(e.Extension?.Name, "PDF", StringComparison.OrdinalIgnoreCase)) return;
            e.Cancel = true;
            BeginInvoke(new Action(() => XuatTep("PDF", "PDF (*.pdf)|*.pdf", "BaoCao.pdf")));
        }

        public void XuatTep(string dinhDang, string boLoc, string tenGoiY)
        {
            try
            {
                using (var sfd = new SaveFileDialog { Filter = boLoc, FileName = tenGoiY })
                {
                    if (sfd.ShowDialog(this) != DialogResult.OK) return;
                    // Tắt nhúng subset font giúp tránh lỗi MDA PInvokeStackImbalance (FontPackage::CreateFontPackage) khi debug F5 bản 32-bit trên VS
                    string deviceInfo = string.Equals(dinhDang, "PDF", StringComparison.OrdinalIgnoreCase)
                        ? "<DeviceInfo><EmbedFonts>None</EmbedFonts></DeviceInfo>"
                        : null;
                    File.WriteAllBytes(sfd.FileName, reportViewer1.LocalReport.Render(dinhDang, deviceInfo));
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất tệp báo cáo: " + LayThongBaoGoc(ex), "Lỗi xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
