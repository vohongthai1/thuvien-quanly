// File: QuanLyThongTinCaNhan.aspx.cs

using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class QuanLyThongTinCaNhan : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng đã đăng nhập và là Độc giả chưa
            if (Session["MaDocGia"] == null || Session["Role"]?.ToString() != "Độc Giả")
            {
                Response.Redirect("DangNhap.aspx");
            }

            if (!IsPostBack)
            {
                LoadThongTinDocGia();
            }
        }

        private void LoadThongTinDocGia()
        {
            string maDocGia = Session["MaDocGia"].ToString();

            try
            {
                string sql = "SELECT HoTen, NgaySinh, GioiTinh, DiaChi, SoDienThoai, Email FROM DocGia WHERE MaDocGia = @MaDocGia";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaDocGia", maDocGia)
                };

                DataTable dt = db.LoadData(sql, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtHoTen.Text = row["HoTen"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtDiaChi.Text = row["DiaChi"].ToString();
                    txtSoDienThoai.Text = row["SoDienThoai"].ToString();

                    if (row["NgaySinh"] != DBNull.Value)
                    {
                        txtNgaySinh.Text = Convert.ToDateTime(row["NgaySinh"]).ToString("yyyy-MM-dd");
                    }

                    if (row["GioiTinh"] != DBNull.Value)
                    {
                        ddlGioiTinh.SelectedValue = row["GioiTinh"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi tải thông tin: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string maDocGia = Session["MaDocGia"].ToString();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string ngaySinh = txtNgaySinh.Text;
            string gioiTinh = ddlGioiTinh.SelectedValue;

            // Xử lý Ngày Sinh (chuyển về DBNull nếu để trống)
            object ngaySinhParam = DBNull.Value;
            if (!string.IsNullOrEmpty(ngaySinh))
            {
                ngaySinhParam = Convert.ToDateTime(ngaySinh);
            }

            try
            {
                string sqlUpdate = @"
                    UPDATE DocGia SET 
                        HoTen = @HoTen, 
                        NgaySinh = @NgaySinh, 
                        GioiTinh = @GioiTinh, 
                        DiaChi = @DiaChi, 
                        SoDienThoai = @SoDienThoai
                    WHERE MaDocGia = @MaDocGia";

                SqlParameter[] updateParams = {
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@NgaySinh", ngaySinhParam),
                    new SqlParameter("@GioiTinh", gioiTinh),
                    new SqlParameter("@DiaChi", diaChi),
                    new SqlParameter("@SoDienThoai", soDienThoai),
                    new SqlParameter("@MaDocGia", maDocGia)
                };

                int rowsAffected = db.Nonquery(sqlUpdate, updateParams);

                if (rowsAffected > 0)
                {
                    // Cập nhật lại Session HoTen (để menu hiển thị đúng)
                    Session["HoTen"] = hoTen;
                    lblMessage.Text = "Cập nhật thông tin thành công!";
                    lblMessage.CssClass = "text-success";
                }
                else
                {
                    lblMessage.Text = "Không có thay đổi nào được lưu.";
                    lblMessage.CssClass = "text-warning";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi cập nhật: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }

        protected void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Trong ứng dụng thực tế, nên chuyển hướng đến một trang riêng để đổi mật khẩu
            Response.Redirect("DoiMatKhau.aspx");
        }
    }
}