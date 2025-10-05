using System;
using System.Data;
using System.Data.SqlClient;

namespace ThuVienDTU
{
    public partial class DangNhap : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMessage.Text = "";
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string matkhau = txtMatKhau.Text.Trim(); 

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matkhau))
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ Email và Mật khẩu.";
                return;
            }

            string sqlThuThu = @"SELECT MaThuThu, HoTen, VaiTro 
                                 FROM ThuThu 
                                 WHERE Email=@Email AND MatKhau=@MatKhau AND TrangThai=1";

            DataTable dtThuThu = db.LoadData(sqlThuThu, new SqlParameter[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@MatKhau", matkhau)
            });

            if (dtThuThu.Rows.Count > 0)
            {
               
                Session["LoggedIn"] = true;
                Session["Role"] = dtThuThu.Rows[0]["VaiTro"].ToString(); 
                Session["HoTen"] = dtThuThu.Rows[0]["HoTen"].ToString();
                Session["MaThuThu"] = dtThuThu.Rows[0]["MaThuThu"].ToString();

                Response.Redirect("TrangChu.aspx");
                return;
            }

            string sqlDocGia = @"SELECT MaDocGia, HoTen
                                 FROM DocGia 
                                 WHERE Email=@Email AND MatKhau=@MatKhau AND TrangThai=1";

            DataTable dtDocGia = db.LoadData(sqlDocGia, new SqlParameter[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@MatKhau", matkhau)
            });

            if (dtDocGia.Rows.Count > 0)
            {
                Session["LoggedIn"] = true;
                Session["Role"] = "Độc Giả";
                Session["HoTen"] = dtDocGia.Rows[0]["HoTen"].ToString();
                Session["MaDocGia"] = dtDocGia.Rows[0]["MaDocGia"].ToString();

                Response.Redirect("TrangChu.aspx");
                return;
            }

            lblMessage.Text = "Sai Email hoặc Mật khẩu!";
        }
    }
}