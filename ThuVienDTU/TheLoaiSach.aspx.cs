using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class TheLoaiSach : System.Web.UI.Page
    {
        // Khởi tạo đối tượng kết nối
        LopKetNoi kn = new LopKetNoi();

        // Sự kiện khi trang load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra đăng nhập (nếu cần)
                if (Session["MaThuThu"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                // Load danh sách thể loại lần đầu
                LoadDanhSach();
            }
        }

        /// <summary>
        /// Load danh sách thể loại vào GridView
        /// </summary>
        private void LoadDanhSach()
        {
            try
            {
                string sql = "SELECT * FROM TheLoai ORDER BY TenTheLoai";
                DataTable dt = kn.LoadData(sql);
                gvTheLoai.DataSource = dt;
                gvTheLoai.DataBind();
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi load dữ liệu: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Xử lý sự kiện click nút Tìm kiếm
        /// </summary>
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();

                // Nếu không nhập gì thì load tất cả
                if (string.IsNullOrEmpty(tuKhoa))
                {
                    LoadDanhSach();
                    return;
                }

                // Tìm kiếm theo tên hoặc mô tả
                string sql = "SELECT * FROM TheLoai WHERE TenTheLoai LIKE @TuKhoa OR MoTa LIKE @TuKhoa";
                SqlParameter[] param = {
                    new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
                };

                DataTable dt = kn.LoadData(sql, param);
                gvTheLoai.DataSource = dt;
                gvTheLoai.DataBind();

                HienThongBao($"Tìm thấy {dt.Rows.Count} kết quả", "info");
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi tìm kiếm: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Xử lý sự kiện click nút Thêm mới
        /// </summary>
        protected void btnThemMoi_Click(object sender, EventArgs e)
        {
            // Reset form
            hfMaTheLoai.Value = "";
            txtTenTheLoai.Text = "";
            txtMoTa.Text = "";
            lblTieuDeForm.Text = "Thêm Thể Loại Mới";

            // Hiển thị form
            pnlForm.Visible = true;
        }

        /// <summary>
        /// Xử lý sự kiện click nút Sửa trong GridView
        /// </summary>
        protected void gvTheLoai_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                // Lấy mã thể loại từ DataKeys
                int maTheLoai = Convert.ToInt32(gvTheLoai.DataKeys[e.NewEditIndex].Value);

                // Truy vấn thông tin thể loại
                string sql = "SELECT * FROM TheLoai WHERE MaTheLoai = @MaTheLoai";
                SqlParameter[] param = {
                    new SqlParameter("@MaTheLoai", maTheLoai)
                };

                DataTable dt = kn.LoadData(sql, param);

                if (dt.Rows.Count > 0)
                {
                    // Đổ dữ liệu vào form
                    hfMaTheLoai.Value = dt.Rows[0]["MaTheLoai"].ToString();
                    txtTenTheLoai.Text = dt.Rows[0]["TenTheLoai"].ToString();
                    txtMoTa.Text = dt.Rows[0]["MoTa"].ToString();
                    lblTieuDeForm.Text = "Chỉnh Sửa Thể Loại";

                    // Hiển thị form
                    pnlForm.Visible = true;
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi load dữ liệu: " + ex.Message, "danger");
            }

            // Hủy chế độ edit của GridView
            e.Cancel = true;
        }

        /// <summary>
        /// Xử lý sự kiện click nút Xóa trong GridView
        /// </summary>
        protected void gvTheLoai_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Lấy mã thể loại
                int maTheLoai = Convert.ToInt32(gvTheLoai.DataKeys[e.RowIndex].Value);

                // Kiểm tra có sách thuộc thể loại này không
                string sqlKiemTra = "SELECT COUNT(*) FROM Sach WHERE MaTheLoai = @MaTheLoai";
                SqlParameter[] paramKT = {
                    new SqlParameter("@MaTheLoai", maTheLoai)
                };

                int soSach = Convert.ToInt32(kn.Scalar(sqlKiemTra, paramKT));

                if (soSach > 0)
                {
                    HienThongBao($"Không thể xóa! Thể loại này có {soSach} sách.", "warning");
                    return;
                }

                // Xóa thể loại
                string sql = "DELETE FROM TheLoai WHERE MaTheLoai = @MaTheLoai";
                SqlParameter[] param = {
                    new SqlParameter("@MaTheLoai", maTheLoai)
                };

                int ketQua = kn.Nonquery(sql, param);

                if (ketQua > 0)
                {
                    HienThongBao("Xóa thể loại thành công!", "success");
                    LoadDanhSach();
                }
                else
                {
                    HienThongBao("Xóa thể loại thất bại!", "danger");
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi xóa: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Xử lý sự kiện click nút Lưu (Thêm mới hoặc Cập nhật)
        /// </summary>
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Debug: Hiển thị thông tin
                string debugInfo = $"Page.IsValid: {Page.IsValid}<br/>";
                debugInfo += $"TenTheLoai: '{txtTenTheLoai.Text}'<br/>";
                debugInfo += $"MoTa: '{txtMoTa.Text}'<br/>";
                debugInfo += $"MaTheLoai: '{hfMaTheLoai.Value}'<br/>";

                // Kiểm tra validation
                if (!Page.IsValid)
                {
                    debugInfo += "Validation failed!<br/>";
                    pnlDebug.Visible = true;
                    lblDebug.Text = debugInfo;
                    HienThongBao("Vui lòng kiểm tra dữ liệu nhập vào!", "warning");
                    pnlForm.Visible = true; // Giữ form hiển thị
                    return;
                }

                string tenTheLoai = txtTenTheLoai.Text.Trim();
                string moTa = txtMoTa.Text.Trim();

                if (string.IsNullOrEmpty(tenTheLoai))
                {
                    HienThongBao("Tên thể loại không được để trống!", "warning");
                    pnlForm.Visible = true;
                    return;
                }

                debugInfo += $"After Trim - TenTheLoai: '{tenTheLoai}'<br/>";

                // Kiểm tra trùng tên thể loại
                string sqlKiemTra = "SELECT COUNT(*) FROM TheLoai WHERE TenTheLoai = @TenTheLoai";
                if (!string.IsNullOrEmpty(hfMaTheLoai.Value))
                {
                    sqlKiemTra += " AND MaTheLoai != @MaTheLoai";
                }

                debugInfo += $"SQL Check: {sqlKiemTra}<br/>";

                SqlParameter[] paramKT = string.IsNullOrEmpty(hfMaTheLoai.Value)
                    ? new SqlParameter[] { new SqlParameter("@TenTheLoai", tenTheLoai) }
                    : new SqlParameter[] {
                        new SqlParameter("@TenTheLoai", tenTheLoai),
                        new SqlParameter("@MaTheLoai", hfMaTheLoai.Value)
                    };

                object scalarResult = kn.Scalar(sqlKiemTra, paramKT);
                debugInfo += $"Scalar Result: {scalarResult}<br/>";

                int count = Convert.ToInt32(scalarResult);
                debugInfo += $"Count: {count}<br/>";

                if (count > 0)
                {
                    HienThongBao("Tên thể loại đã tồn tại!", "warning");
                    pnlForm.Visible = true;
                    pnlDebug.Visible = true;
                    lblDebug.Text = debugInfo;
                    return;
                }

                string sql;
                SqlParameter[] param;

                // Phân biệt Thêm mới hay Cập nhật
                if (string.IsNullOrEmpty(hfMaTheLoai.Value))
                {
                    // THÊM MỚI
                    sql = "INSERT INTO TheLoai (TenTheLoai, MoTa) VALUES (@TenTheLoai, @MoTa)";
                    param = new SqlParameter[] {
                        new SqlParameter("@TenTheLoai", tenTheLoai),
                        new SqlParameter("@MoTa", string.IsNullOrEmpty(moTa) ? (object)DBNull.Value : moTa)
                    };
                    debugInfo += "Mode: INSERT<br/>";
                }
                else
                {
                    // CẬP NHẬT
                    sql = "UPDATE TheLoai SET TenTheLoai = @TenTheLoai, MoTa = @MoTa WHERE MaTheLoai = @MaTheLoai";
                    param = new SqlParameter[] {
                        new SqlParameter("@TenTheLoai", tenTheLoai),
                        new SqlParameter("@MoTa", string.IsNullOrEmpty(moTa) ? (object)DBNull.Value : moTa),
                        new SqlParameter("@MaTheLoai", hfMaTheLoai.Value)
                    };
                    debugInfo += "Mode: UPDATE<br/>";
                }

                debugInfo += $"SQL: {sql}<br/>";

                // Thực thi câu lệnh SQL
                int ketQua = kn.Nonquery(sql, param);

                debugInfo += $"Rows Affected: {ketQua}<br/>";

                if (ketQua > 0)
                {
                    string thongBao = string.IsNullOrEmpty(hfMaTheLoai.Value)
                        ? "Thêm mới thành công!"
                        : "Cập nhật thành công!";

                    HienThongBao(thongBao, "success");

                    // Load lại danh sách
                    LoadDanhSach();

                    // Ẩn form
                    pnlForm.Visible = false;

                    // Reset form
                    hfMaTheLoai.Value = "";
                    txtTenTheLoai.Text = "";
                    txtMoTa.Text = "";

                    // Ẩn debug
                    pnlDebug.Visible = false;
                }
                else
                {
                    HienThongBao("Lưu thông tin thất bại! Không có dòng nào bị ảnh hưởng.", "danger");
                    pnlDebug.Visible = true;
                    lblDebug.Text = debugInfo + "<br/><strong>ERROR: No rows affected!</strong>";
                    pnlForm.Visible = true;
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi lưu: " + ex.Message, "danger");
                pnlDebug.Visible = true;
                lblDebug.Text = $"<strong>EXCEPTION:</strong><br/>{ex.Message}<br/><br/><strong>Stack Trace:</strong><br/>{ex.StackTrace}";
                pnlForm.Visible = true;
            }
        }

        /// <summary>
        /// Xử lý sự kiện click nút Hủy
        /// </summary>
        protected void btnHuy_Click(object sender, EventArgs e)
        {
            // Ẩn form
            pnlForm.Visible = false;

            // Reset form
            hfMaTheLoai.Value = "";
            txtTenTheLoai.Text = "";
            txtMoTa.Text = "";
        }

        /// <summary>
        /// Hiển thị thông báo cho người dùng
        /// </summary>
        /// <param name="thongBao">Nội dung thông báo</param>
        /// <param name="loai">Loại: success, danger, warning, info</param>
        private void HienThongBao(string thongBao, string loai)
        {
            pnlThongBao.Visible = true;
            pnlThongBao.CssClass = $"alert alert-{loai} alert-dismissible fade show";
            lblThongBao.Text = thongBao;
        }
    }
}