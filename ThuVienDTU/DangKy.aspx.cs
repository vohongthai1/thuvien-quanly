using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Text; // Giữ lại nếu cần cho các hàm khác

namespace ThuVienDTU
{
    public partial class DangKy : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Không cần logic Page_Load phức tạp cho trang Đăng Ký
        }

        // [ĐÃ XÓA]: Hàm HashPassword đã được loại bỏ để sử dụng mật khẩu plain text

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string matKhau = txtMatKhau.Text; 
            try
            {
                string sqlCheckEmail = "SELECT COUNT(*) FROM DocGia WHERE Email = @Email";
                SqlParameter[] checkParams = { new SqlParameter("@Email", email) };
                int count = Convert.ToInt32(kn.Scalar(sqlCheckEmail, checkParams));
                if (count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "EmailExists",
                        "alert('Email này đã được sử dụng. Vui lòng chọn Email khác hoặc Đăng Nhập.');", true);
                    return;
                }
                string sqlInsert = @"
                    INSERT INTO DocGia (HoTen, Email, MatKhau, NgayDangKy, TrangThai)
                    VALUES (@HoTen, @Email, @MatKhau, GETDATE(), 1)";

                SqlParameter[] insertParams = {
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@MatKhau", matKhau) 
                };

                int rowsAffected = kn.Nonquery(sqlInsert, insertParams);
                if (rowsAffected > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Success",
                        "alert('Đăng ký tài khoản thành công! Vui lòng Đăng Nhập.'); window.location.href='DangNhap.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Failed",
                        "alert('Đăng ký không thành công. Vui lòng thử lại.');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Error",
                    $"alert('Lỗi hệ thống khi đăng ký: {ex.Message}');", true);
            }
        }
    }
}