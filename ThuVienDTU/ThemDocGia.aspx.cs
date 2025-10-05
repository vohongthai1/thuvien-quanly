using System;
using System.Data;
using System.Data.SqlClient;

namespace ThuVienDTU
{
    public partial class ThemDocGia : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string hoTen = txtHoTen.Text.Trim();
                string email = txtEmail.Text.Trim();
                string sdt = txtSoDienThoai.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();

                if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(email))
                {
                    lblThongBao.Text = "Vui lòng nhập đầy đủ Họ Tên và Email!";
                    return;
                }

                // Kiểm tra email đã tồn tại chưa
                string sqlCheck = "SELECT COUNT(*) FROM DocGia WHERE Email=@Email";
                SqlParameter[] paramCheck = {
                    new SqlParameter("@Email", email)
                };
                int count = Convert.ToInt32(kn.Scalar(sqlCheck, paramCheck));
                if (count > 0)
                {
                    lblThongBao.Text = "Email này đã được sử dụng. Vui lòng chọn email khác!";
                    return;
                }

                // Thêm độc giả mới
                string sql = "INSERT INTO DocGia (HoTen, Email, SoDienThoai, DiaChi) VALUES (@HoTen, @Email, @SDT, @DiaChi)";
                SqlParameter[] parameters = {
                    new SqlParameter("@HoTen", hoTen),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@SDT", sdt),
                    new SqlParameter("@DiaChi", diaChi)
                };

                int result = kn.Nonquery(sql, parameters);
                if (result > 0)
                {
                    Response.Redirect("DanhSachDocGia.aspx");
                }
                else
                {
                    lblThongBao.Text = "Thêm độc giả thất bại, vui lòng thử lại.";
                }
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Lỗi: " + ex.Message;
            }
        }
    }
}
