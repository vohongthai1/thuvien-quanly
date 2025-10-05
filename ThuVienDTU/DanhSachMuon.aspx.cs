using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class DanhSachMuon : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập - Chỉ Thủ Thư được truy cập
            if (Session["MaThuThu"] == null)
            {
                Response.Redirect("DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDanhSachYeuCau();
            }
        }

        /// <summary>
        /// Load danh sách yêu cầu mượn sách
        /// </summary>
        private void LoadDanhSachYeuCau()
        {
            try
            {
                string trangThai = ddlLocTrangThai.SelectedValue;
                string tuKhoa = txtTimKiem.Text.Trim();

                string sql = @"
                    SELECT 
                        pm.MaPhieuMuon,
                        pm.MaDocGia,
                        dg.HoTen AS TenDocGia,
                        dg.SoDienThoai,
                        dg.Email,
                        pm.NgayMuon,
                        pm.NgayHenTra,
                        pm.NgayTraThucTe,
                        pm.TrangThai,
                        pm.GhiChu,
                        COUNT(ct.MaChiTiet) AS SoSachMuon,
                        STRING_AGG(s.TenSach, ', ') AS DanhSachSach
                    FROM PhieuMuon pm
                    INNER JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                    LEFT JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                    LEFT JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE 1=1";

                // Lọc theo trạng thái
                if (trangThai != "Tất cả")
                {
                    sql += " AND pm.TrangThai = @TrangThai";
                }

                // Tìm kiếm theo tên độc giả hoặc mã phiếu
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    sql += " AND (dg.HoTen LIKE @TuKhoa OR CAST(pm.MaPhieuMuon AS NVARCHAR) LIKE @TuKhoa)";
                }

                sql += @" 
                    GROUP BY pm.MaPhieuMuon, pm.MaDocGia, dg.HoTen, dg.SoDienThoai, 
                             dg.Email, pm.NgayMuon, pm.NgayHenTra, pm.NgayTraThucTe, 
                             pm.TrangThai, pm.GhiChu
                    ORDER BY 
                        CASE pm.TrangThai 
                            WHEN N'Chờ duyệt' THEN 1 
                            WHEN N'Đang mượn' THEN 2 
                            ELSE 3 
                        END,
                        pm.NgayMuon DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@TrangThai", trangThai),
                    new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
                };

                DataTable dt = kn.LoadData(sql, parameters);

                gvDanhSachMuon.DataSource = dt;
                gvDanhSachMuon.DataBind();

                lblTongSo.Text = $"Tổng số: {dt.Rows.Count} yêu cầu";
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi tải danh sách: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Xử lý phân trang
        /// </summary>
        protected void gvDanhSachMuon_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDanhSachMuon.PageIndex = e.NewPageIndex;
            LoadDanhSachYeuCau();
        }

        /// <summary>
        /// Xử lý các command từ GridView
        /// </summary>
        protected void gvDanhSachMuon_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maPhieuMuon = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "XemChiTiet")
            {
                Response.Redirect($"ChiTietPhieuMuon.aspx?MaPhieuMuon={maPhieuMuon}");
            }
            else if (e.CommandName == "DuyetPhieu")
            {
                DuyetPhieuMuon(maPhieuMuon);
            }
            else if (e.CommandName == "TuChoiPhieu")
            {
                TuChoiPhieuMuon(maPhieuMuon);
            }
        }

        /// <summary>
        /// Duyệt phiếu mượn - Cập nhật trạng thái và trừ số lượng sách
        /// </summary>
        private void DuyetPhieuMuon(int maPhieuMuon)
        {
            SqlConnection conn = null;
            SqlTransaction tran = null;

            try
            {
                conn = new SqlConnection(kn.GetConnectionString());
                conn.Open();
                tran = conn.BeginTransaction();

                // 1. Kiểm tra số lượng sách còn đủ không
                string sqlCheck = @"
                    SELECT ct.MaSach, ct.SoLuongMuon, s.SoLuong, s.TenSach
                    FROM ChiTietPhieuMuon ct
                    INNER JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE ct.MaPhieuMuon = @MaPhieuMuon";

                DataTable dtCheck = new DataTable();
                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                {
                    cmdCheck.Parameters.AddWithValue("@MaPhieuMuon", maPhieuMuon);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmdCheck))
                    {
                        da.Fill(dtCheck);
                    }
                }

                foreach (DataRow row in dtCheck.Rows)
                {
                    int soLuongTon = Convert.ToInt32(row["SoLuong"]);
                    int soLuongMuon = Convert.ToInt32(row["SoLuongMuon"]);

                    if (soLuongTon < soLuongMuon)
                    {
                        string tenSach = row["TenSach"].ToString();
                        throw new Exception($"Sách '{tenSach}' không đủ số lượng trong kho!");
                    }
                }

                // 2. Cập nhật trạng thái phiếu mượn
                string sqlUpdatePhieu = @"
                    UPDATE PhieuMuon 
                    SET TrangThai = N'Đang mượn',
                        MaThuThu = @MaThuThu,
                        GhiChu = N'Đã duyệt lúc ' + CONVERT(NVARCHAR, GETDATE(), 120)
                    WHERE MaPhieuMuon = @MaPhieuMuon";

                using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdatePhieu, conn, tran))
                {
                    cmdUpdate.Parameters.AddWithValue("@MaPhieuMuon", maPhieuMuon);
                    cmdUpdate.Parameters.AddWithValue("@MaThuThu", Session["MaThuThu"]);
                    cmdUpdate.ExecuteNonQuery();
                }

                // 3. Cập nhật trạng thái chi tiết phiếu mượn
                string sqlUpdateChiTiet = @"
                    UPDATE ChiTietPhieuMuon 
                    SET TrangThai = N'Đang mượn'
                    WHERE MaPhieuMuon = @MaPhieuMuon";

                using (SqlCommand cmdChiTiet = new SqlCommand(sqlUpdateChiTiet, conn, tran))
                {
                    cmdChiTiet.Parameters.AddWithValue("@MaPhieuMuon", maPhieuMuon);
                    cmdChiTiet.ExecuteNonQuery();
                }

                // 4. Trừ số lượng sách trong kho
                string sqlUpdateSach = @"
                    UPDATE s
                    SET s.SoLuong = s.SoLuong - ct.SoLuongMuon
                    FROM Sach s
                    INNER JOIN ChiTietPhieuMuon ct ON s.MaSach = ct.MaSach
                    WHERE ct.MaPhieuMuon = @MaPhieuMuon";

                using (SqlCommand cmdSach = new SqlCommand(sqlUpdateSach, conn, tran))
                {
                    cmdSach.Parameters.AddWithValue("@MaPhieuMuon", maPhieuMuon);
                    cmdSach.ExecuteNonQuery();
                }

                tran.Commit();

                ScriptManager.RegisterStartupScript(this, GetType(), "success",
                    "alert('Đã duyệt phiếu mượn thành công!'); window.location.href='DanhSachMuon.aspx';", true);
            }
            catch (Exception ex)
            {
                if (tran != null) tran.Rollback();
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi khi duyệt phiếu: {ex.Message}');", true);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        /// <summary>
        /// Từ chối phiếu mượn
        /// </summary>
        private void TuChoiPhieuMuon(int maPhieuMuon)
        {
            try
            {
                string sql = @"
                    UPDATE PhieuMuon 
                    SET TrangThai = N'Đã hủy',
                        MaThuThu = @MaThuThu,
                        GhiChu = N'Từ chối lúc ' + CONVERT(NVARCHAR, GETDATE(), 120)
                    WHERE MaPhieuMuon = @MaPhieuMuon;

                    UPDATE ChiTietPhieuMuon 
                    SET TrangThai = N'Đã hủy'
                    WHERE MaPhieuMuon = @MaPhieuMuon";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaPhieuMuon", maPhieuMuon),
                    new SqlParameter("@MaThuThu", Session["MaThuThu"])
                };

                kn.Nonquery(sql, parameters);

                ScriptManager.RegisterStartupScript(this, GetType(), "success",
                    "alert('Đã từ chối phiếu mượn!'); location.reload();", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi khi từ chối: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Tìm kiếm
        /// </summary>
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachYeuCau();
        }

        /// <summary>
        /// Lọc theo trạng thái
        /// </summary>
        protected void ddlLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachYeuCau();
        }

        /// <summary>
        /// Format trạng thái với màu sắc
        /// </summary>
        protected void gvDanhSachMuon_RowDataBound(object sender, GridViewRowEventArgs e)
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

                // Hiển thị/ẩn nút duyệt/từ chối
                LinkButton btnDuyet = (LinkButton)e.Row.FindControl("btnDuyet");
                LinkButton btnTuChoi = (LinkButton)e.Row.FindControl("btnTuChoi");

                if (trangThai == "Chờ duyệt")
                {
                    btnDuyet.Visible = true;
                    btnTuChoi.Visible = true;
                }
                else
                {
                    btnDuyet.Visible = false;
                    btnTuChoi.Visible = false;
                }
            }
        }
    }
}