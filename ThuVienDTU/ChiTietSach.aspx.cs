using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ThuVienDTU
{
    public partial class ChiTietSach : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["MaSach"] != null)
                {
                    int maSach;
                    if (int.TryParse(Request.QueryString["MaSach"], out maSach))
                    {
                        LoadChiTietSach(maSach);
                    }
                    else
                    {
                        // Mã sách không hợp lệ
                        Response.Redirect("TrangChu.aspx");
                    }
                }
                else
                {
                    // Không có mã sách
                    Response.Redirect("TrangChu.aspx");
                }
            }
        }

        private void LoadChiTietSach(int maSach)
        {
            try
            {
                string sql = @"
                    SELECT 
                        s.TenSach, s.HinhAnh, s.Gia, s.SoLuong, s.NamXuatBan, s.SoTrang, s.MoTa,
                        tg.TenTacGia, tl.TenTheLoai, nxb.TenNXB
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                    LEFT JOIN NhaXuatBan nxb ON s.MaNXB = nxb.MaNXB
                    WHERE s.MaSach = @MaSach AND s.TrangThai = 1";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaSach", maSach)
                };

                DataTable dt = kn.LoadData(sql, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Gán dữ liệu vào các control
                    lblTenSach.Text = row["TenSach"].ToString();
                    lblTenTacGia.Text = row["TenTacGia"].ToString();
                    lblTenTheLoai.Text = row["TenTheLoai"].ToString();
                    lblTenNXB.Text = row["TenNXB"].ToString();
                    lblNamXuatBan.Text = row["NamXuatBan"].ToString();
                    lblSoTrang.Text = row["SoTrang"].ToString();
                    lblGia.Text = string.Format("{0:N0} VNĐ", row["Gia"]);
                    lblMoTa.Text = row["MoTa"].ToString();
                    lblSoLuong.Text = row["SoLuong"].ToString();
                    imgSach.ImageUrl = "images/books/" + row["HinhAnh"].ToString();

                    // Thiết lập tiêu đề trang
                    Page.Title = row["TenSach"].ToString() + " - Thư Viện DTU";

                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    // Xác định vai trò đăng nhập
                    string role = Session["Role"] != null ? Session["Role"].ToString() : "";

                    // Chỉ hiển thị nút Mượn nếu còn sách và là Độc Giả
                    if (soLuong > 0 && role == "Độc Giả")
                    {
                        btnMuonSach.Visible = true;
                        lblTrangThai.Text = "<span class='badge bg-success'>Còn sách</span>";
                    }
                    else
                    {
                        btnMuonSach.Visible = false;
                        lblTrangThai.Text = (soLuong > 0)
                            ? "<span class='badge bg-info'>Chỉ dành cho độc giả</span>"
                            : "<span class='badge bg-danger'>Hết sách</span>";
                    }
                }
                else
                {
                    Response.Redirect("TrangChu.aspx");
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Lỗi load chi tiết sách: {ex.Message}');</script>");
            }
        }

        protected void btnMuonSach_Click(object sender, EventArgs e)
        {
            string role = Session["Role"] != null ? Session["Role"].ToString() : "";

            // Chỉ cho Độc Giả được mượn
            if (role == "Độc Giả")
            {
                int maSach = int.Parse(Request.QueryString["MaSach"]);
                Response.Redirect($"YeuCauMuonSach.aspx?MaSach={maSach}");
            }
            else
            {
                Response.Write("<script>alert('Chỉ độc giả mới được mượn sách!');</script>");
            }
        }
    }
}
