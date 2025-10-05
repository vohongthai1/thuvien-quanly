using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class LichSuMuon : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        private int MaDocGiaHienTai
        {
            get
            {
                if (Session["MaDocGia"] != null)
                {
                    return Convert.ToInt32(Session["MaDocGia"]);
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập
            if (MaDocGiaHienTai == 0)
            {
                Response.Redirect("DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadThongTinDocGia();
                LoadLichSuMuon();
                LoadThongKe();
            }
        }

        /// <summary>
        /// Load thông tin độc giả
        /// </summary>
        private void LoadThongTinDocGia()
        {
            try
            {
                string sql = "SELECT HoTen, Email, SoDienThoai FROM DocGia WHERE MaDocGia = @MaDocGia";
                SqlParameter[] parameters = { new SqlParameter("@MaDocGia", MaDocGiaHienTai) };
                DataTable dt = kn.LoadData(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    lblHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                    lblEmail.Text = dt.Rows[0]["Email"].ToString();
                    lblSoDienThoai.Text = dt.Rows[0]["SoDienThoai"].ToString();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi tải thông tin: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Load lịch sử mượn sách của độc giả
        /// </summary>
        private void LoadLichSuMuon()
        {
            try
            {
                string trangThai = ddlLocTrangThai.SelectedValue;
                string tuKhoa = txtTimKiem.Text.Trim();

                string sql = @"
                    SELECT 
                        pm.MaPhieuMuon,
                        pm.NgayMuon,
                        pm.NgayHenTra,
                        pm.NgayTraThucTe,
                        pm.TrangThai,
                        pm.GhiChu,
                        COUNT(ct.MaChiTiet) AS SoSachMuon,
                        STRING_AGG(s.TenSach, ', ') AS DanhSachSach,
                        STRING_AGG(CAST(ct.SoLuongMuon AS NVARCHAR), ', ') AS SoLuongMuon,
                        CASE 
                            WHEN pm.TrangThai = N'Đang mượn' AND pm.NgayHenTra < GETDATE() 
                            THEN DATEDIFF(DAY, pm.NgayHenTra, GETDATE())
                            ELSE 0 
                        END AS SoNgayQuaHan
                    FROM PhieuMuon pm
                    LEFT JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                    LEFT JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE pm.MaDocGia = @MaDocGia";

                // Lọc theo trạng thái
                if (trangThai != "Tất cả")
                {
                    sql += " AND pm.TrangThai = @TrangThai";
                }

                // Tìm kiếm theo tên sách
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    sql += " AND s.TenSach LIKE @TuKhoa";
                }

                sql += @"
                    GROUP BY pm.MaPhieuMuon, pm.NgayMuon, pm.NgayHenTra, 
                             pm.NgayTraThucTe, pm.TrangThai, pm.GhiChu
                    ORDER BY pm.NgayMuon DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaDocGia", MaDocGiaHienTai),
                    new SqlParameter("@TrangThai", trangThai),
                    new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
                };

                DataTable dt = kn.LoadData(sql, parameters);

                // Cập nhật trạng thái Quá hạn tự động
                foreach (DataRow row in dt.Rows)
                {
                    if (row["TrangThai"].ToString() == "Đang mượn" &&
                        Convert.ToInt32(row["SoNgayQuaHan"]) > 0)
                    {
                        row["TrangThai"] = "Quá hạn";
                    }
                }

                gvLichSuMuon.DataSource = dt;
                gvLichSuMuon.DataBind();

                lblTongSoPhieu.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi tải lịch sử: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Load thống kê tổng quan
        /// </summary>
        private void LoadThongKe()
        {
            try
            {
                string sql = @"
                    SELECT 
                        COUNT(DISTINCT pm.MaPhieuMuon) AS TongPhieu,
                        SUM(CASE WHEN pm.TrangThai = N'Đang mượn' THEN 1 ELSE 0 END) AS DangMuon,
                        SUM(CASE WHEN pm.TrangThai = N'Chờ duyệt' THEN 1 ELSE 0 END) AS ChoDuyet,
                        SUM(CASE WHEN pm.TrangThai = N'Đã trả' THEN 1 ELSE 0 END) AS DaTra,
                        SUM(CASE WHEN pm.TrangThai = N'Đang mượn' AND pm.NgayHenTra < GETDATE() THEN 1 ELSE 0 END) AS QuaHan
                    FROM PhieuMuon pm
                    WHERE pm.MaDocGia = @MaDocGia";

                SqlParameter[] parameters = { new SqlParameter("@MaDocGia", MaDocGiaHienTai) };
                DataTable dt = kn.LoadData(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTongPhieu.Text = row["TongPhieu"].ToString();
                    lblDangMuon.Text = row["DangMuon"].ToString();
                    lblChoDuyet.Text = row["ChoDuyet"].ToString();
                    lblDaTra.Text = row["DaTra"].ToString();
                    lblQuaHan.Text = row["QuaHan"].ToString();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi tải thống kê: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Xử lý phân trang
        /// </summary>
        protected void gvLichSuMuon_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLichSuMuon.PageIndex = e.NewPageIndex;
            LoadLichSuMuon();
        }

        /// <summary>
        /// Xử lý command từ GridView
        /// </summary>
        protected void gvLichSuMuon_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maPhieuMuon = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "XemChiTiet")
            {
                Response.Redirect($"ChiTietPhieuMuon.aspx?MaPhieuMuon={maPhieuMuon}");
            }
            else if (e.CommandName == "HuyPhieu")
            {
                HuyPhieuMuon(maPhieuMuon);
            }
        }

        /// <summary>
        /// Độc giả hủy phiếu mượn (chỉ với trạng thái Chờ duyệt)
        /// </summary>
        private void HuyPhieuMuon(int maPhieuMuon)
        {
            try
            {
                // Kiểm tra trạng thái trước khi hủy
                string sqlCheck = @"
                    SELECT TrangThai 
                    FROM PhieuMuon 
                    WHERE MaPhieuMuon = @MaPhieuMuon AND MaDocGia = @MaDocGia";

                SqlParameter[] paramsCheck = {
                    new SqlParameter("@MaPhieuMuon", maPhieuMuon),
                    new SqlParameter("@MaDocGia", MaDocGiaHienTai)
                };

                object result = kn.Scalar(sqlCheck, paramsCheck);

                if (result != null && result.ToString() == "Chờ duyệt")
                {
                    string sql = @"
                        UPDATE PhieuMuon 
                        SET TrangThai = N'Đã hủy',
                            GhiChu = N'Độc giả hủy yêu cầu lúc ' + CONVERT(NVARCHAR, GETDATE(), 120)
                        WHERE MaPhieuMuon = @MaPhieuMuon AND MaDocGia = @MaDocGia;

                        UPDATE ChiTietPhieuMuon 
                        SET TrangThai = N'Đã hủy'
                        WHERE MaPhieuMuon = @MaPhieuMuon";

                    SqlParameter[] parameters = {
                        new SqlParameter("@MaPhieuMuon", maPhieuMuon),
                        new SqlParameter("@MaDocGia", MaDocGiaHienTai)
                    };

                    kn.Nonquery(sql, parameters);

                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        "alert('Đã hủy yêu cầu mượn sách thành công!'); window.location.href='LichSuMuon.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "warning",
                        "alert('Chỉ có thể hủy phiếu ở trạng thái Chờ duyệt!');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi khi hủy phiếu: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Tìm kiếm
        /// </summary>
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadLichSuMuon();
        }

        /// <summary>
        /// Lọc theo trạng thái
        /// </summary>
        protected void ddlLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLichSuMuon();
        }

        /// <summary>
        /// Format dữ liệu khi render row
        /// </summary>
        protected void gvLichSuMuon_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string trangThai = DataBinder.Eval(e.Row.DataItem, "TrangThai").ToString();
                Label lblTrangThai = (Label)e.Row.FindControl("lblTrangThai");

                if (lblTrangThai != null)
                {
                    lblTrangThai.Text = trangThai;

                    switch (trangThai)
                    {
                        case "Chờ duyệt":
                            lblTrangThai.CssClass = "badge bg-warning text-dark";
                            break;
                        case "Đang mượn":
                            lblTrangThai.CssClass = "badge bg-primary";
                            break;
                        case "Đã trả":
                            lblTrangThai.CssClass = "badge bg-success";
                            break;
                        case "Quá hạn":
                            lblTrangThai.CssClass = "badge bg-danger";
                            break;
                        case "Đã hủy":
                            lblTrangThai.CssClass = "badge bg-secondary";
                            break;
                    }
                }

                // Hiển thị cảnh báo quá hạn
                int soNgayQuaHan = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "SoNgayQuaHan"));
                if (soNgayQuaHan > 0)
                {
                    Label lblCanhBao = (Label)e.Row.FindControl("lblCanhBao");
                    if (lblCanhBao != null)
                    {
                        lblCanhBao.Text = $"<span class='text-danger'><i class='fas fa-exclamation-triangle'></i> Quá hạn {soNgayQuaHan} ngày</span>";
                        lblCanhBao.Visible = true;
                    }
                }

                // Chỉ hiển thị nút Hủy với phiếu Chờ duyệt
                LinkButton btnHuy = (LinkButton)e.Row.FindControl("btnHuy");
                if (btnHuy != null)
                {
                    btnHuy.Visible = (trangThai == "Chờ duyệt");
                }
            }
        }

        /// <summary>
        /// Làm mới dữ liệu
        /// </summary>
        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            ddlLocTrangThai.SelectedValue = "Tất cả";
            LoadLichSuMuon();
            LoadThongKe();
        }
    }
}