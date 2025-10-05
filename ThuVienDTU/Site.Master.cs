// File: Site.Master.cs (Phiên bản Cuối cùng & Đã Sửa Lỗi Logic)

using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace ThuVienDTU
{
    public partial class Site : System.Web.UI.MasterPage
    {
        // Các control menu quản trị
        protected HtmlGenericControl menuSach;
        protected HtmlGenericControl menuDocGia;
        protected HtmlGenericControl menuMuonTra;
        protected HtmlGenericControl menuThongKe;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Luôn gọi HandleLoginStatus
            HandleLoginStatus();
        }

        private void HandleLoginStatus()
        {
            // Lấy các control chính (Đã cập nhật để dùng pnlUserStatus mới)
            var pnlDangNhapDangKy = FindControl("pnlDangNhapDangKy") as HtmlGenericControl;
            var lblHoTen = FindControl("lblHoTenDocGia") as Label;
            var pnlThuThu = FindControl("pnlThuThu") as HtmlGenericControl;

            // Khối mới
            var pnlDocGiaLinks = FindControl("pnlDocGiaLinks") as HtmlGenericControl;
            var pnlUserStatus = FindControl("pnlUserStatus") as HtmlGenericControl;

            // Kiểm tra trạng thái và vai trò
            bool isLoggedIn = Session["LoggedIn"] != null && (bool)Session["LoggedIn"] == true;
            string role = Session["Role"]?.ToString();

            // CHUẨN HÓA VAI TRÒ
            string normalizedRole = role?.Trim().ToUpper() ?? string.Empty;
            bool isThuThuOrAdmin = (normalizedRole == "THỦ THƯ" || normalizedRole == "ADMIN");
            bool isDocGia = (normalizedRole == "ĐỘC GIẢ");

            if (isLoggedIn)
            {
                // Ẩn đăng nhập/đăng ký
                if (pnlDangNhapDangKy != null) pnlDangNhapDangKy.Visible = false;

                // 1. MENU CHUNG (Tên & Đăng Xuất): Luôn hiện cho người dùng đăng nhập
                if (pnlUserStatus != null) pnlUserStatus.Visible = true;
                if (lblHoTen != null) lblHoTen.Text = Session["HoTen"]?.ToString();

                // 2. MENU THỦ THƯ: Chỉ hiện nếu là Admin/Thủ thư
                if (pnlThuThu != null) pnlThuThu.Visible = isThuThuOrAdmin;

                // 3. MENU ĐỘC GIẢ (Links): Chỉ hiện nếu là Độc giả
                if (pnlDocGiaLinks != null) pnlDocGiaLinks.Visible = isDocGia;
            }
            else
            {
                // Chưa đăng nhập: Chỉ hiện Đăng nhập/Đăng ký
                if (pnlDangNhapDangKy != null) pnlDangNhapDangKy.Visible = true;
                if (pnlThuThu != null) pnlThuThu.Visible = false;
                if (pnlUserStatus != null) pnlUserStatus.Visible = false;
                if (pnlDocGiaLinks != null) pnlDocGiaLinks.Visible = false;
            }
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("TrangChu.aspx");
        }
    }
}