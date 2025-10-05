using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class TrangChu : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadThongKe();
                LoadSachMoi();
                LoadSachPhoBien();
            }
        }

        /// <summary>
        /// Load thống kê tổng quan
        /// </summary>
        private void LoadThongKe()
        {
            try
            {
                // Tổng số sách
                string sqlTongSach = "SELECT COUNT(*) FROM Sach WHERE TrangThai = 1";
                int tongSach = Convert.ToInt32(kn.Scalar(sqlTongSach));
                lblTongSach.Text = tongSach.ToString();

                // Tổng số độc giả
                string sqlDocGia = "SELECT COUNT(*) FROM DocGia WHERE TrangThai = 1";
                int tongDocGia = Convert.ToInt32(kn.Scalar(sqlDocGia));
                lblDocGia.Text = tongDocGia.ToString();

                // Số sách đang mượn
                string sqlSachMuon = "SELECT COUNT(*) FROM ChiTietPhieuMuon WHERE TrangThai = N'Đang mượn'";
                int sachMuon = Convert.ToInt32(kn.Scalar(sqlSachMuon));
                lblSachMuon.Text = sachMuon.ToString();

                // Tổng thể loại
                string sqlTheLoai = "SELECT COUNT(*) FROM TheLoai";
                int tongTheLoai = Convert.ToInt32(kn.Scalar(sqlTheLoai));
                lblTheLoai.Text = tongTheLoai.ToString();
            }
            catch (Exception ex)
            {
                // Log error hoặc hiển thị thông báo
                Response.Write($"<script>alert('Lỗi load thống kê: {ex.Message}');</script>");
            }
        }

        /// <summary>
        /// Load sách mới nhất (8 cuốn)
        /// </summary>
        private void LoadSachMoi()
        {
            try
            {
                string sql = @"
                    SELECT TOP 8 
                        s.MaSach, s.TenSach, s.HinhAnh, s.Gia, s.SoLuong, s.NamXuatBan,
                        tg.TenTacGia, tl.TenTheLoai
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                    WHERE s.TrangThai = 1
                    ORDER BY s.NgayThem DESC";

                DataTable dt = kn.LoadData(sql);
                rptSachMoi.DataSource = dt;
                rptSachMoi.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Lỗi load sách mới: {ex.Message}');</script>");
            }
        }

        /// <summary>
        /// Load sách phổ biến (được mượn nhiều nhất)
        /// </summary>
        private void LoadSachPhoBien()
        {
            try
            {
                string sql = @"
                    SELECT TOP 6
                        s.MaSach, s.TenSach, s.HinhAnh, s.SoLuong, s.NamXuatBan,
                        tg.TenTacGia, 
                        ISNULL(ct.SoLanMuon, 0) as SoLanMuon
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    LEFT JOIN (
                        SELECT MaSach, COUNT(*) as SoLanMuon
                        FROM ChiTietPhieuMuon
                        GROUP BY MaSach
                    ) ct ON s.MaSach = ct.MaSach
                    WHERE s.TrangThai = 1
                    ORDER BY ISNULL(ct.SoLanMuon, 0) DESC, s.NgayThem DESC";

                DataTable dt = kn.LoadData(sql);
                rptSachPhoBien.DataSource = dt;
                rptSachPhoBien.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Lỗi load sách phổ biến: {ex.Message}');</script>");
            }
        }

        /// <summary>
        /// Xử lý tìm kiếm sách
        /// </summary>
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                    "alert('Vui lòng nhập từ khóa tìm kiếm!');", true);
                return;
            }

            try
            {
                // Tìm kiếm sách theo tên sách, tác giả, thể loại
                string sql = @"
                    SELECT 
                        s.MaSach, s.TenSach, s.HinhAnh, s.Gia, s.SoLuong, s.NamXuatBan,
                        tg.TenTacGia, tl.TenTheLoai
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                    WHERE s.TrangThai = 1 
                    AND (s.TenSach LIKE N'%' + @tukhoa + '%' 
                         OR tg.TenTacGia LIKE N'%' + @tukhoa + '%' 
                         OR tl.TenTheLoai LIKE N'%' + @tukhoa + '%')
                    ORDER BY s.NgayThem DESC";

                // Sử dụng parameter để tránh SQL Injection
                System.Data.SqlClient.SqlParameter[] parameters = {
                    new System.Data.SqlClient.SqlParameter("@tukhoa", tuKhoa)
                };

                DataTable dt = kn.LoadData(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptSachMoi.DataSource = dt;
                    rptSachMoi.DataBind();

                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        $"alert('Tìm thấy {dt.Rows.Count} kết quả!');", true);
                }
                else
                {
                    // Hiển thị thông báo không tìm thấy
                    rptSachMoi.DataSource = null;
                    rptSachMoi.DataBind();

                    ScriptManager.RegisterStartupScript(this, GetType(), "notfound",
                        "alert('Không tìm thấy sách nào phù hợp!');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Lỗi tìm kiếm: {ex.Message}');", true);
            }
        }
        protected void btnXemChiTiet_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "XemChiTiet")
            {
                string maSach = e.CommandArgument.ToString();
                // Chuyển hướng sang trang chi tiết
                Response.Redirect("ChiTietSach.aspx?MaSach=" + maSach);
            }
        }


        /// <summary>
        /// Reset về trang chủ ban đầu
        /// </summary>
        public void ResetTrangChu()
        {
            txtTimKiem.Text = "";
            LoadSachMoi();
            LoadSachPhoBien();
        }
    }
}