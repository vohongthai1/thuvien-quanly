using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

namespace ThuVienDTU
{
    public partial class ThongKe : System.Web.UI.Page
    {
        private LopThongKe thongKe = new LopThongKe();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra đăng nhập và quyền thủ thư
                if (Session["MaThuThu"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                // Load dữ liệu mặc định
                LoadDuLieuMacDinh();
            }
        }

        /// <summary>
        /// Load dữ liệu mặc định khi vào trang
        /// </summary>
        private void LoadDuLieuMacDinh()
        {
            try
            {
                // Tạo DataTable mẫu
                DataTable dt = new DataTable();
                dt.Columns.Add("STT", typeof(int));
                dt.Columns.Add("Loại", typeof(string));
                dt.Columns.Add("Số lượng", typeof(int));
                dt.Columns.Add("Thời gian", typeof(string));

                // Thêm dữ liệu mẫu
                dt.Rows.Add(1, "Mượn sách", 120, "Tháng 9/2025");
                dt.Rows.Add(2, "Trả sách", 100, "Tháng 9/2025");

                gvBaoCao.DataSource = dt;
                gvBaoCao.DataBind();
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi: " + ex.Message, false);
            }
        }

        /// <summary>
        /// Xử lý sự kiện xem báo cáo
        /// </summary>
        protected void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                string loaiBaoCao = ddlLoaiBaoCao.SelectedValue;
                DataTable dt = null;

                switch (loaiBaoCao)
                {
                    case "muon_theo_ngay":
                        dt = LayBaoCaoMuonTheoNgay();
                        break;

                    case "tra_theo_ngay":
                        dt = LayBaoCaoTraTheoNgay();
                        break;

                    case "sach_muon_nhieu":
                        dt = thongKe.ThongKeSachMuonNhieuNhat(20);
                        FormatTableColumns(dt, "Sách mượn nhiều");
                        break;

                    case "doc_gia_tich_cuc":
                        dt = thongKe.ThongKeDocGiaMuonNhieuNhat(20);
                        FormatTableColumns(dt, "Độc giả tích cực");
                        break;

                    case "sach_qua_han":
                        dt = thongKe.ThongKeSachQuaHan();
                        FormatTableColumns(dt, "Sách quá hạn");
                        break;

                    case "theo_the_loai":
                        dt = thongKe.ThongKeSachTheoTheLoai();
                        FormatTableColumns(dt, "Theo thể loại");
                        break;

                    default:
                        dt = LayBaoCaoMuonTheoNgay();
                        break;
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Thêm cột STT nếu chưa có
                    if (!dt.Columns.Contains("STT"))
                    {
                        DataColumn sttCol = new DataColumn("STT", typeof(int));
                        dt.Columns.Add(sttCol);
                        sttCol.SetOrdinal(0); // Đưa lên đầu

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dt.Rows[i]["STT"] = i + 1;
                        }
                    }

                    gvBaoCao.DataSource = dt;
                    gvBaoCao.DataBind();

                    HienThiThongBao($"Tìm thấy {dt.Rows.Count} kết quả", true);
                }
                else
                {
                    LoadDuLieuMacDinh(); // Load lại dữ liệu mẫu
                    HienThiThongBao("Không có dữ liệu. Hiển thị dữ liệu mẫu.", false);
                }
            }
            catch (Exception ex)
            {
                LoadDuLieuMacDinh();
                HienThiThongBao("Lỗi: " + ex.Message, false);
            }
        }

        /// <summary>
        /// Lấy báo cáo mượn theo ngày
        /// </summary>
        private DataTable LayBaoCaoMuonTheoNgay()
        {
            DateTime tuNgay = DateTime.Now.AddMonths(-1);
            DateTime denNgay = DateTime.Now;

            DataTable dt = thongKe.ThongKeMuonSachTheoNgay(tuNgay, denNgay);

            if (dt.Rows.Count == 0)
            {
                // Tạo dữ liệu mẫu nếu không có dữ liệu thực
                dt = new DataTable();
                dt.Columns.Add("STT", typeof(int));
                dt.Columns.Add("Loại", typeof(string));
                dt.Columns.Add("Số lượng", typeof(int));
                dt.Columns.Add("Thời gian", typeof(string));
                dt.Rows.Add(1, "Mượn sách", 120, "Tháng " + DateTime.Now.Month + "/" + DateTime.Now.Year);
                return dt;
            }

            // Format lại tên cột
            if (dt.Columns.Contains("Ngay"))
                dt.Columns["Ngay"].ColumnName = "Thời gian";
            if (dt.Columns.Contains("SoLuong"))
                dt.Columns["SoLuong"].ColumnName = "Số lượng";
            if (dt.Columns.Contains("LoaiGiaoDich"))
                dt.Columns["LoaiGiaoDich"].ColumnName = "Loại";

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo trả theo ngày
        /// </summary>
        private DataTable LayBaoCaoTraTheoNgay()
        {
            DateTime tuNgay = DateTime.Now.AddMonths(-1);
            DateTime denNgay = DateTime.Now;

            DataTable dt = thongKe.ThongKeTraSachTheoNgay(tuNgay, denNgay);

            if (dt.Rows.Count == 0)
            {
                // Tạo dữ liệu mẫu
                dt = new DataTable();
                dt.Columns.Add("STT", typeof(int));
                dt.Columns.Add("Loại", typeof(string));
                dt.Columns.Add("Số lượng", typeof(int));
                dt.Columns.Add("Thời gian", typeof(string));
                dt.Rows.Add(1, "Trả sách", 100, "Tháng " + DateTime.Now.Month + "/" + DateTime.Now.Year);
                return dt;
            }

            // Format lại tên cột
            if (dt.Columns.Contains("Ngay"))
                dt.Columns["Ngay"].ColumnName = "Thời gian";
            if (dt.Columns.Contains("SoLuong"))
                dt.Columns["SoLuong"].ColumnName = "Số lượng";
            if (dt.Columns.Contains("LoaiGiaoDich"))
                dt.Columns["LoaiGiaoDich"].ColumnName = "Loại";

            return dt;
        }

        /// <summary>
        /// Format tên các cột trong bảng
        /// </summary>
        private void FormatTableColumns(DataTable dt, string loai)
        {
            if (dt == null || dt.Rows.Count == 0) return;

            // Đổi tên các cột tiếng Anh sang tiếng Việt
            foreach (DataColumn col in dt.Columns)
            {
                switch (col.ColumnName.ToLower())
                {
                    case "masach":
                        col.ColumnName = "Mã sách";
                        break;
                    case "tensach":
                        col.ColumnName = "Tên sách";
                        break;
                    case "tentacgia":
                        col.ColumnName = "Tác giả";
                        break;
                    case "solanmuon":
                        col.ColumnName = "Số lần mượn";
                        break;
                    case "madocgia":
                        col.ColumnName = "Mã độc giả";
                        break;
                    case "hoten":
                        col.ColumnName = "Họ tên";
                        break;
                    case "sodienthoai":
                        col.ColumnName = "Số điện thoại";
                        break;
                    case "tentheloai":
                        col.ColumnName = "Thể loại";
                        break;
                    case "soluongsach":
                        col.ColumnName = "Số đầu sách";
                        break;
                    case "tongsoluong":
                        col.ColumnName = "Tổng số lượng";
                        break;
                }
            }
        }

        /// <summary>
        /// Xuất báo cáo ra PDF (HTML)
        /// </summary>
        protected void btnXuatPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvBaoCao.Rows.Count == 0)
                {
                    HienThiThongBao("Không có dữ liệu để xuất", false);
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.Append("<html><head><meta charset='utf-8'>");
                sb.Append("<style>");
                sb.Append("body { font-family: Arial, sans-serif; margin: 20px; }");
                sb.Append("h2 { text-align: center; color: #333; }");
                sb.Append("table { width: 100%; border-collapse: collapse; margin: 20px 0; }");
                sb.Append("th, td { border: 1px solid #ddd; padding: 12px; text-align: center; }");
                sb.Append("th { background-color: #f8f9fa; font-weight: bold; }");
                sb.Append("</style></head><body>");
                sb.Append("<h2>BÁO CÁO THỐNG KÊ THƯ VIỆN DTU</h2>");
                sb.Append("<p><b>Loại báo cáo:</b> " + ddlLoaiBaoCao.SelectedItem.Text + "</p>");
                sb.Append("<p><b>Ngày xuất:</b> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</p>");

                sb.Append("<table>");
                sb.Append("<tr>");

                // Header từ GridView
                for (int i = 0; i < gvBaoCao.HeaderRow.Cells.Count; i++)
                {
                    sb.Append("<th>" + gvBaoCao.HeaderRow.Cells[i].Text + "</th>");
                }
                sb.Append("</tr>");

                // Dữ liệu từ GridView
                foreach (GridViewRow row in gvBaoCao.Rows)
                {
                    sb.Append("<tr>");
                    foreach (TableCell cell in row.Cells)
                    {
                        sb.Append("<td>" + cell.Text + "</td>");
                    }
                    sb.Append("</tr>");
                }

                sb.Append("</table></body></html>");

                Response.Clear();
                Response.ContentType = "text/html";
                Response.AddHeader("content-disposition", "attachment;filename=BaoCao_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".html");
                Response.Write(sb.ToString());
                Response.End();
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi khi xuất PDF: " + ex.Message, false);
            }
        }

        /// <summary>
        /// Xuất báo cáo ra Excel
        /// </summary>
        protected void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvBaoCao.Rows.Count == 0)
                {
                    HienThiThongBao("Không có dữ liệu để xuất", false);
                    return;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=BaoCao_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls");
                Response.Charset = "UTF-8";
                Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.ContentType = "application/vnd.ms-excel";

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        gvBaoCao.RenderControl(hw);

                        string style = @"<style> 
                            table { border-collapse: collapse; } 
                            th, td { border: 1px solid black; padding: 8px; text-align: center; }
                            th { background-color: #f8f9fa; font-weight: bold; }
                            </style>";

                        Response.Write(style);
                        Response.Write(sw.ToString());
                    }
                }
                Response.End();
            }
            catch (Exception ex)
            {
                HienThiThongBao("Lỗi khi xuất Excel: " + ex.Message, false);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for export
        }

        /// <summary>
        /// Hiển thị thông báo
        /// </summary>
        private void HienThiThongBao(string message, bool isSuccess)
        {
            pnlThongBao.Visible = true;
            lblThongBao.Text = message;
            divThongBao.Attributes["class"] = isSuccess ? "alert alert-success" : "alert alert-warning";
        }
    }
}