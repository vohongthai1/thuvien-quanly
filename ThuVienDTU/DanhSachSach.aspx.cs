using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ThuVienDTU
{
    public partial class DanhSachSach : System.Web.UI.Page
    {
        LopKetNoi kn = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                LoadSach();
                ClearForm();
            }
        }

        /// <summary>
        /// Load danh sách sách (kèm tên tác giả, thể loại, NXB).
        /// </summary>
        private void LoadSach(string keyword = "")
        {
            try
            {
                string sql = @"
                    SELECT s.MaSach, s.TenSach,
                           ISNULL(tg.TenTacGia, N'') AS TenTacGia,
                           ISNULL(tl.TenTheLoai, N'') AS TenTheLoai,
                           ISNULL(nxb.TenNXB, N'') AS TenNXB,
                           s.NamXuatBan, s.SoTrang, s.Gia, s.SoLuong, s.NgayThem,
                           s.MaTacGia, s.MaTheLoai, s.MaNXB, s.MoTa
                    FROM Sach s
                    LEFT JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                    LEFT JOIN TheLoai tl ON s.MaTheLoai = tl.MaTheLoai
                    LEFT JOIN NhaXuatBan nxb ON s.MaNXB = nxb.MaNXB
                ";

                SqlParameter[] prms = null;
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " WHERE s.TenSach LIKE @kw OR tg.TenTacGia LIKE @kw OR tl.TenTheLoai LIKE @kw OR nxb.TenNXB LIKE @kw";
                    prms = new SqlParameter[] { new SqlParameter("@kw", "%" + keyword + "%") };
                }

                sql += " ORDER BY s.NgayThem DESC";

                DataTable dt = (prms == null) ? kn.LoadData(sql) : kn.LoadData(sql, prms);
                gvSach.DataSource = dt;
                gvSach.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi tải danh sách sách: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        /// <summary>
        /// Load tác giả / thể loại / NXB vào dropdowns.
        /// </summary>
        private void LoadDropdowns()
        {
            try
            {
                // TacGia
                DataTable dtTacGia = kn.LoadData("SELECT MaTacGia, TenTacGia FROM TacGia ORDER BY TenTacGia");
                ddlTacGia.Items.Clear();
                ddlTacGia.Items.Add(new ListItem("-- Chọn Tác Giả --", ""));
                foreach (DataRow row in dtTacGia.Rows)
                {
                    ddlTacGia.Items.Add(new ListItem(row["TenTacGia"].ToString(), row["MaTacGia"].ToString()));
                }

                // TheLoai
                DataTable dtTheLoai = kn.LoadData("SELECT MaTheLoai, TenTheLoai FROM TheLoai ORDER BY TenTheLoai");
                ddlTheLoai.Items.Clear();
                ddlTheLoai.Items.Add(new ListItem("-- Chọn Thể Loại --", ""));
                foreach (DataRow row in dtTheLoai.Rows)
                {
                    ddlTheLoai.Items.Add(new ListItem(row["TenTheLoai"].ToString(), row["MaTheLoai"].ToString()));
                }

                // NhaXuatBan
                DataTable dtNXB = kn.LoadData("SELECT MaNXB, TenNXB FROM NhaXuatBan ORDER BY TenNXB");
                ddlNXB.Items.Clear();
                ddlNXB.Items.Add(new ListItem("-- Chọn NXB --", ""));
                foreach (DataRow row in dtNXB.Rows)
                {
                    ddlNXB.Items.Add(new ListItem(row["TenNXB"].ToString(), row["MaNXB"].ToString()));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi tải dữ liệu phụ trợ: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSach(txtSearch.Text.Trim());
        }

        protected void gvSach_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSach.PageIndex = e.NewPageIndex;
            LoadSach(txtSearch.Text.Trim());
        }

        /// <summary>
        /// Xử lý Sửa / Xóa từ GridView
        /// </summary>
        protected void gvSach_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null) return;
            if (!int.TryParse(e.CommandArgument.ToString(), out int maSach)) return;

            if (e.CommandName == "Sua")
            {
                LoadDataToForm(maSach);
            }
            else if (e.CommandName == "Xoa")
            {
                DeleteSach(maSach);
            }
        }

        /// <summary>
        /// Load dữ liệu sách vào form để sửa
        /// </summary>
        private void LoadDataToForm(int maSach)
        {
            try
            {
                // Load lại dropdowns để đảm bảo có đầy đủ items
                LoadDropdowns();

                string sql = "SELECT * FROM Sach WHERE MaSach = @MaSach";
                DataTable dt = kn.LoadData(sql, new SqlParameter[] { new SqlParameter("@MaSach", maSach) });

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("Không tìm thấy sách.", "warning");
                    return;
                }

                DataRow r = dt.Rows[0];

                // Gán giá trị vào các controls
                hdMaSach.Value = r["MaSach"].ToString();
                txtTenSach.Text = r["TenSach"]?.ToString() ?? "";
                txtNamXB.Text = r["NamXuatBan"] == DBNull.Value ? "" : r["NamXuatBan"].ToString();
                txtSoTrang.Text = r["SoTrang"] == DBNull.Value ? "" : r["SoTrang"].ToString();
                txtGia.Text = r["Gia"] == DBNull.Value ? "" : r["Gia"].ToString();
                txtSoLuong.Text = r["SoLuong"] == DBNull.Value ? "" : r["SoLuong"].ToString();
                txtMoTa.Text = r["MoTa"]?.ToString() ?? "";

                // Gán dropdown
                SelectDropdownValue(ddlTacGia, r["MaTacGia"]);
                SelectDropdownValue(ddlTheLoai, r["MaTheLoai"]);
                SelectDropdownValue(ddlNXB, r["MaNXB"]);

                // Hiển thị modal với cách cải tiến
                ShowModal();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi tải thông tin sách: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        /// <summary>
        /// Xóa sách
        /// </summary>
        private void DeleteSach(int maSach)
        {
            try
            {
                string sql = "DELETE FROM Sach WHERE MaSach = @MaSach";
                kn.Nonquery(sql, new SqlParameter[] { new SqlParameter("@MaSach", maSach) });
                ShowMessage("Xóa sách thành công!", "success");
                LoadSach(txtSearch.Text.Trim());
            }
            catch (SqlException ex)
            {
                ShowMessage("Xóa thất bại: " + Server.HtmlEncode(ex.Message), "danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        /// <summary>
        /// Lưu sách (Thêm hoặc Cập nhật)
        /// </summary>
        protected void btnLuuSach_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtTenSach.Text))
                {
                    ShowMessage("Vui lòng nhập Tên Sách.", "warning");
                    ShowModal(); // Hiện lại modal khi có lỗi
                    return;
                }

                if (string.IsNullOrEmpty(ddlTacGia.SelectedValue))
                {
                    ShowMessage("Vui lòng chọn Tác Giả.", "warning");
                    ShowModal();
                    return;
                }

                if (string.IsNullOrEmpty(ddlTheLoai.SelectedValue))
                {
                    ShowMessage("Vui lòng chọn Thể Loại.", "warning");
                    ShowModal();
                    return;
                }

                if (string.IsNullOrEmpty(ddlNXB.SelectedValue))
                {
                    ShowMessage("Vui lòng chọn Nhà Xuất Bản.", "warning");
                    ShowModal();
                    return;
                }

                // Parse numeric fields
                int.TryParse(txtNamXB.Text.Trim(), out int namXB);
                int.TryParse(txtSoTrang.Text.Trim(), out int soTrang);
                decimal.TryParse(txtGia.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal gia);
                int.TryParse(txtSoLuong.Text.Trim(), out int soLuong);

                int maTacGia = int.Parse(ddlTacGia.SelectedValue);
                int maTheLoai = int.Parse(ddlTheLoai.SelectedValue);
                int maNXB = int.Parse(ddlNXB.SelectedValue);

                // Prepare parameters
                SqlParameter[] prms = new SqlParameter[]
                {
                    new SqlParameter("@TenSach", txtTenSach.Text.Trim()),
                    new SqlParameter("@MaTacGia", maTacGia),
                    new SqlParameter("@MaTheLoai", maTheLoai),
                    new SqlParameter("@MaNXB", maNXB),
                    new SqlParameter("@NamXuatBan", namXB > 0 ? (object)namXB : DBNull.Value),
                    new SqlParameter("@SoTrang", soTrang > 0 ? (object)soTrang : DBNull.Value),
                    new SqlParameter("@Gia", gia > 0 ? (object)gia : DBNull.Value),
                    new SqlParameter("@SoLuong", soLuong >= 0 ? (object)soLuong : DBNull.Value),
                    new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(txtMoTa.Text) ? (object)DBNull.Value : txtMoTa.Text.Trim())
                };

                if (string.IsNullOrEmpty(hdMaSach.Value)) // Thêm mới
                {
                    string sql = @"
                        INSERT INTO Sach (TenSach, MaTacGia, MaTheLoai, MaNXB, NamXuatBan, SoTrang, Gia, SoLuong, MoTa, NgayThem)
                        VALUES (@TenSach, @MaTacGia, @MaTheLoai, @MaNXB, @NamXuatBan, @SoTrang, @Gia, @SoLuong, @MoTa, GETDATE())";
                    kn.Nonquery(sql, prms);
                    ShowMessage("Thêm sách thành công!", "success");
                }
                else // Cập nhật
                {
                    if (!int.TryParse(hdMaSach.Value, out int maSach))
                    {
                        ShowMessage("Mã sách không hợp lệ.", "danger");
                        return;
                    }

                    var list = new System.Collections.Generic.List<SqlParameter>(prms);
                    list.Add(new SqlParameter("@MaSach", maSach));

                    string sql = @"
                        UPDATE Sach SET TenSach=@TenSach, MaTacGia=@MaTacGia, MaTheLoai=@MaTheLoai, MaNXB=@MaNXB,
                            NamXuatBan=@NamXuatBan, SoTrang=@SoTrang, Gia=@Gia, SoLuong=@SoLuong, MoTa=@MoTa
                        WHERE MaSach=@MaSach";
                    kn.Nonquery(sql, list.ToArray());
                    ShowMessage("Cập nhật sách thành công!", "success");
                }

                // Hide modal
                HideModal();

                // Refresh data
                LoadSach(txtSearch.Text.Trim());
                ClearForm();
            }
            catch (SqlException ex)
            {
                ShowMessage("Lỗi SQL: " + Server.HtmlEncode(ex.Message), "danger");
                ShowModal(); // Hiện lại modal khi có lỗi
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi: " + Server.HtmlEncode(ex.Message), "danger");
                ShowModal(); // Hiện lại modal khi có lỗi
            }
        }

        #region Helper Methods

        /// <summary>
        /// Hiển thị thông báo
        /// </summary>
        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = $"<span class='text-{type}'>{message}</span>";
        }

        /// <summary>
        /// Hiển thị modal
        /// </summary>
        private void ShowModal()
        {
            string script = @"
                if (typeof $ !== 'undefined' && $.fn.modal) {
                    // jQuery + Bootstrap
                    $('#modalSach').modal('show');
                } else if (typeof bootstrap !== 'undefined') {
                    // Bootstrap 5 vanilla JS
                    var modalEl = document.getElementById('modalSach');
                    if (modalEl) {
                        var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                        modal.show();
                    }
                } else {
                    // Fallback
                    setTimeout(function() {
                        var modalEl = document.getElementById('modalSach');
                        if (modalEl && typeof bootstrap !== 'undefined') {
                            var modal = new bootstrap.Modal(modalEl);
                            modal.show();
                        }
                    }, 100);
                }
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", script, true);
        }

        /// <summary>
        /// Ẩn modal
        /// </summary>
        private void HideModal()
        {
            string script = @"
                if (typeof $ !== 'undefined' && $.fn.modal) {
                    $('#modalSach').modal('hide');
                } else if (typeof bootstrap !== 'undefined') {
                    var modalEl = document.getElementById('modalSach');
                    if (modalEl) {
                        var modal = bootstrap.Modal.getInstance(modalEl);
                        if (modal) modal.hide();
                    }
                }
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "HideModal", script, true);
        }

        /// <summary>
        /// Chọn giá trị cho dropdown
        /// </summary>
        private void SelectDropdownValue(DropDownList ddl, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                ddl.SelectedIndex = 0;
                return;
            }

            string strValue = value.ToString();
            ListItem item = ddl.Items.FindByValue(strValue);

            if (item != null)
                ddl.SelectedValue = strValue;
            else
                ddl.SelectedIndex = 0;
        }

        /// <summary>
        /// Reset form về trạng thái mặc định
        /// </summary>
        private void ClearForm()
        {
            hdMaSach.Value = "";
            txtTenSach.Text = "";
            txtNamXB.Text = "";
            txtSoTrang.Text = "";
            txtGia.Text = "";
            txtSoLuong.Text = "";
            txtMoTa.Text = "";

            if (ddlTacGia.Items.Count > 0) ddlTacGia.SelectedIndex = 0;
            if (ddlTheLoai.Items.Count > 0) ddlTheLoai.SelectedIndex = 0;
            if (ddlNXB.Items.Count > 0) ddlNXB.SelectedIndex = 0;
        }

        #endregion
    }
}