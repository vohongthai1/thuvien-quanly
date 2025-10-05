using System;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;

namespace ThuVienDTU
{
    public partial class YeuCauMuonSach : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();
        private int MaDocGiaHienTai
        {
            get
            {
                // Lấy MaDocGia từ Session (Đảm bảo độc giả đã đăng nhập)
                if (Session["MaDocGia"] != null)
                {
                    return Convert.ToInt32(Session["MaDocGia"]);
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (MaDocGiaHienTai == 0)
            {
                // Chuyển hướng nếu chưa đăng nhập
                Response.Redirect("DangNhap.aspx");
            }

            if (!IsPostBack)
            {
                // Đặt ngày hẹn trả mặc định (ví dụ: 7 ngày sau)
                txtNgayHenTra.Text = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

                if (Request.QueryString["MaSach"] != null)
                {
                    int maSach;
                    if (int.TryParse(Request.QueryString["MaSach"], out maSach))
                    {
                        LoadChiTietSach(maSach);
                    }
                }
            }
        }

        /// <summary>
        /// Tải chi tiết sách để hiển thị xác nhận cho độc giả
        /// </summary>
        private void LoadChiTietSach(int maSach)
        {
            try
            {
                string sql = @"
                    SELECT s.TenSach, s.HinhAnh, s.SoLuong, tg.TenTacGia
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    WHERE s.MaSach = @MaSach AND s.TrangThai = 1";

                SqlParameter[] parameters = { new SqlParameter("@MaSach", maSach) };
                DataTable dt = kn.LoadData(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTenSach.Text = row["TenSach"].ToString();
                    lblTacGia.Text = row["TenTacGia"].ToString();
                    lblSoLuongTon.Text = row["SoLuong"].ToString();
                    imgSach.ImageUrl = "images/books/" + row["HinhAnh"].ToString();
                    ViewState["MaSach"] = maSach; // Lưu MaSach để sử dụng khi tạo yêu cầu

                    if (Convert.ToInt32(row["SoLuong"]) == 0)
                    {
                        lblTrangThaiSach.Text = "<span class='text-danger'>Sách đã hết. Vẫn có thể gửi yêu cầu chờ.</span>";
                        btnGuiYeuCau.Enabled = false; // Vẫn cho gửi yêu cầu nếu muốn theo dõi
                    }
                    else
                    {
                        lblTrangThaiSach.Text = "<span class='text-success'>Sách còn trong kho.</span>";
                        btnGuiYeuCau.Enabled = true;
                    }
                }
                else
                {
                    pnlYeuCau.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "notfound", "alert('Không tìm thấy sách bạn muốn mượn!');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error", $"alert('Lỗi tải thông tin sách: {ex.Message}');", true);
            }
        }

        /// <summary>
        /// Độc giả gửi yêu cầu mượn sách.
        /// </summary>
        protected void btnGuiYeuCau_Click(object sender, EventArgs e)
        {
            if (ViewState["MaSach"] == null)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Không có sách được chọn.');", true);
                return;
            }

            DateTime ngayHenTra;
            if (!DateTime.TryParse(txtNgayHenTra.Text, out ngayHenTra) || ngayHenTra <= DateTime.Today)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn Ngày Hẹn Trả hợp lệ (sau hôm nay)!');", true);
                return;
            }

            // Số lượng mượn mặc định là 1 (vì độc giả tự mượn)
            int soLuongMuon = 1;

            // Sử dụng Transaction để đảm bảo cả phiếu mượn và chi tiết được tạo cùng nhau
            SqlTransaction tran = null;
            SqlConnection conn = null;

            try
            {
                conn = new SqlConnection(kn.GetConnectionString());
                conn.Open();
                tran = conn.BeginTransaction();

                // 1. Tạo Phiếu Mượn với trạng thái 'Chờ duyệt'
                string sqlPhieuMuon = @"
                    INSERT INTO PhieuMuon (MaDocGia, NgayMuon, NgayHenTra, TrangThai)
                    OUTPUT INSERTED.MaPhieuMuon 
                    VALUES (@MaDocGia, GETDATE(), @NgayHenTra, N'Chờ duyệt')";

                using (SqlCommand cmdPhieuMuon = new SqlCommand(sqlPhieuMuon, conn, tran))
                {
                    cmdPhieuMuon.Parameters.AddWithValue("@MaDocGia", MaDocGiaHienTai);
                    cmdPhieuMuon.Parameters.AddWithValue("@NgayHenTra", ngayHenTra);

                    int maPhieuMuon = Convert.ToInt32(cmdPhieuMuon.ExecuteScalar());

                    // 2. Thêm Chi Tiết Phiếu Mượn
                    string sqlChiTiet = @"
                        INSERT INTO ChiTietPhieuMuon (MaPhieuMuon, MaSach, SoLuongMuon, TrangThai)
                        VALUES (@MaPhieuMuon, @MaSach, @SoLuongMuon, N'Chờ duyệt')";
                    using (SqlCommand cmdChiTiet = new SqlCommand(sqlChiTiet, conn, tran))
                    {
                        cmdChiTiet.Parameters.AddWithValue("@MaPhieuMuon", maPhieuMuon);
                        cmdChiTiet.Parameters.AddWithValue("@MaSach", ViewState["MaSach"]);
                        cmdChiTiet.Parameters.AddWithValue("@SoLuongMuon", soLuongMuon);
                        cmdChiTiet.ExecuteNonQuery();
                    }

                    tran.Commit();

                    // Hoàn tất
                    pnlYeuCau.Visible = false;
                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        $"alert('Yêu cầu mượn sách đã được gửi thành công! Mã Yêu Cầu: {maPhieuMuon}. Vui lòng chờ thủ thư duyệt.'); window.location.href='LichSuMuon.aspx';", true);
                }
            }
            catch (Exception ex)
            {
                if (tran != null) tran.Rollback();
                ScriptManager.RegisterStartupScript(this, GetType(), "error", $"alert('Lỗi khi gửi yêu cầu: {ex.Message}');", true);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}