using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class DanhSachDocGia : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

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

                LoadData();
            }
        }

        /// <summary>
        /// Load danh sách độc giả
        /// </summary>
        private void LoadData(string keyword = "")
        {
            try
            {
                string sql = "SELECT * FROM DocGia WHERE TrangThai = 1";
                SqlParameter[] parameters = null;

                if (!string.IsNullOrEmpty(keyword))
                {
                    sql += " AND (HoTen LIKE @kw OR Email LIKE @kw)";
                    parameters = new SqlParameter[] {
                        new SqlParameter("@kw", "%" + keyword + "%")
                    };
                }

                sql += " ORDER BY NgayDangKy DESC";

                DataTable dt = parameters == null ? kn.LoadData(sql) : kn.LoadData(sql, parameters);
                gvDocGia.DataSource = dt;
                gvDocGia.DataBind();
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi load dữ liệu: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Tìm kiếm
        /// </summary>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        /// <summary>
        /// Phân trang
        /// </summary>
        protected void gvDocGia_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDocGia.PageIndex = e.NewPageIndex;
            LoadData(txtSearch.Text.Trim());
        }

        /// <summary>
        /// Nút Thêm mới
        /// </summary>
        protected void btnThemMoi_Click(object sender, EventArgs e)
        {
            hfMaDocGia.Value = "";
            txtHoTen.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
            txtNgaySinh.Text = "";
            ddlGioiTinh.SelectedValue = "Nam";
            lblTieuDeForm.Text = "Thêm Độc Giả Mới";
            pnlForm.Visible = true;
        }

        /// <summary>
        /// Sửa độc giả
        /// </summary>
        protected void gvDocGia_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                int maDocGia = Convert.ToInt32(gvDocGia.DataKeys[e.NewEditIndex].Value);

                string sql = "SELECT * FROM DocGia WHERE MaDocGia = @Ma";
                SqlParameter[] param = {
                    new SqlParameter("@Ma", maDocGia)
                };

                DataTable dt = kn.LoadData(sql, param);

                if (dt.Rows.Count > 0)
                {
                    hfMaDocGia.Value = dt.Rows[0]["MaDocGia"].ToString();
                    txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                    txtSoDienThoai.Text = dt.Rows[0]["SoDienThoai"].ToString();
                    txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();

                    if (dt.Rows[0]["NgaySinh"] != DBNull.Value)
                    {
                        txtNgaySinh.Text = Convert.ToDateTime(dt.Rows[0]["NgaySinh"]).ToString("yyyy-MM-dd");
                    }

                    ddlGioiTinh.SelectedValue = dt.Rows[0]["GioiTinh"].ToString();

                    lblTieuDeForm.Text = "Chỉnh Sửa Thông Tin Độc Giả";
                    pnlForm.Visible = true;
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi load dữ liệu: " + ex.Message, "danger");
            }

            e.Cancel = true;
        }

        /// <summary>
        /// Xóa độc giả
        /// </summary>
        protected void gvDocGia_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int maDocGia = Convert.ToInt32(gvDocGia.DataKeys[e.RowIndex].Value);

                // Kiểm tra có phiếu mượn không
                string sqlKiemTra = "SELECT COUNT(*) FROM PhieuMuon WHERE MaDocGia = @Ma";
                SqlParameter[] paramKT = {
                    new SqlParameter("@Ma", maDocGia)
                };

                int soPhieuMuon = Convert.ToInt32(kn.Scalar(sqlKiemTra, paramKT));

                if (soPhieuMuon > 0)
                {
                    HienThongBao($"Không thể xóa! Độc giả này có {soPhieuMuon} phiếu mượn.", "warning");
                    return;
                }

                // Xóa (hoặc update TrangThai = 0)
                string sql = "UPDATE DocGia SET TrangThai = 0 WHERE MaDocGia = @Ma";
                // Hoặc xóa thật: string sql = "DELETE FROM DocGia WHERE MaDocGia = @Ma";

                SqlParameter[] param = {
                    new SqlParameter("@Ma", maDocGia)
                };

                int ketQua = kn.Nonquery(sql, param);

                if (ketQua > 0)
                {
                    HienThongBao("Xóa độc giả thành công!", "success");
                    LoadData();
                }
                else
                {
                    HienThongBao("Xóa thất bại!", "danger");
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi xóa: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Lưu (Thêm/Sửa)
        /// </summary>
        protected void btnLuu_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string hoTen = txtHoTen.Text.Trim();
                string email = txtEmail.Text.Trim();
                string sdt = txtSoDienThoai.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string ngaySinh = txtNgaySinh.Text.Trim();
                string gioiTinh = ddlGioiTinh.SelectedValue;

                // Kiểm tra email trùng
                string sqlKiemTra = "SELECT COUNT(*) FROM DocGia WHERE Email = @Email";
                if (!string.IsNullOrEmpty(hfMaDocGia.Value))
                {
                    sqlKiemTra += " AND MaDocGia != @Ma";
                }

                SqlParameter[] paramKT = string.IsNullOrEmpty(hfMaDocGia.Value)
                    ? new SqlParameter[] { new SqlParameter("@Email", email) }
                    : new SqlParameter[] {
                        new SqlParameter("@Email", email),
                        new SqlParameter("@Ma", hfMaDocGia.Value)
                    };

                int count = Convert.ToInt32(kn.Scalar(sqlKiemTra, paramKT));

                if (count > 0)
                {
                    HienThongBao("Email đã tồn tại!", "warning");
                    pnlForm.Visible = true;
                    return;
                }

                string sql;
                SqlParameter[] param;

                if (string.IsNullOrEmpty(hfMaDocGia.Value))
                {
                    // THÊM MỚI
                    sql = @"INSERT INTO DocGia (HoTen, Email, SoDienThoai, DiaChi, NgaySinh, GioiTinh, NgayDangKy, TrangThai) 
                           VALUES (@HoTen, @Email, @SDT, @DiaChi, @NgaySinh, @GioiTinh, GETDATE(), 1)";

                    param = new SqlParameter[] {
                        new SqlParameter("@HoTen", hoTen),
                        new SqlParameter("@Email", email),
                        new SqlParameter("@SDT", string.IsNullOrEmpty(sdt) ? (object)DBNull.Value : sdt),
                        new SqlParameter("@DiaChi", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi),
                        new SqlParameter("@NgaySinh", string.IsNullOrEmpty(ngaySinh) ? (object)DBNull.Value : ngaySinh),
                        new SqlParameter("@GioiTinh", gioiTinh)
                    };
                }
                else
                {
                    // CẬP NHẬT
                    sql = @"UPDATE DocGia SET HoTen = @HoTen, Email = @Email, SoDienThoai = @SDT, 
                           DiaChi = @DiaChi, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh 
                           WHERE MaDocGia = @Ma";

                    param = new SqlParameter[] {
                        new SqlParameter("@HoTen", hoTen),
                        new SqlParameter("@Email", email),
                        new SqlParameter("@SDT", string.IsNullOrEmpty(sdt) ? (object)DBNull.Value : sdt),
                        new SqlParameter("@DiaChi", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi),
                        new SqlParameter("@NgaySinh", string.IsNullOrEmpty(ngaySinh) ? (object)DBNull.Value : ngaySinh),
                        new SqlParameter("@GioiTinh", gioiTinh),
                        new SqlParameter("@Ma", hfMaDocGia.Value)
                    };
                }

                int ketQua = kn.Nonquery(sql, param);

                if (ketQua > 0)
                {
                    string thongBao = string.IsNullOrEmpty(hfMaDocGia.Value)
                        ? "Thêm độc giả thành công!"
                        : "Cập nhật thông tin thành công!";

                    HienThongBao(thongBao, "success");
                    LoadData();
                    pnlForm.Visible = false;

                    // Reset form
                    hfMaDocGia.Value = "";
                    txtHoTen.Text = "";
                    txtEmail.Text = "";
                    txtSoDienThoai.Text = "";
                    txtDiaChi.Text = "";
                    txtNgaySinh.Text = "";
                }
                else
                {
                    HienThongBao("Lưu thông tin thất bại!", "danger");
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi lưu: " + ex.Message, "danger");
            }
        }

        /// <summary>
        /// Nút Hủy
        /// </summary>
        protected void btnHuy_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = false;
            hfMaDocGia.Value = "";
            txtHoTen.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
            txtNgaySinh.Text = "";
        }

        /// <summary>
        /// Hiển thị thông báo
        /// </summary>
        private void HienThongBao(string thongBao, string loai)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = $"alert alert-{loai} alert-dismissible fade show";
            lblMessage.Text = thongBao;
        }
    }
}