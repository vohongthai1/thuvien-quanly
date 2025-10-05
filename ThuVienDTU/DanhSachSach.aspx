<%@ Page Title="Danh Sách Sách" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanhSachSach.aspx.cs" Inherits="ThuVienDTU.DanhSachSach" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h2 class="mb-3">Danh Sách Sách</h2>

        <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-center mb-3"></asp:Label>

        <div class="input-group mb-3">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Nhập tên sách hoặc tác giả để tìm kiếm" />
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <button type="button" class="btn btn-success ms-2" data-bs-toggle="modal" data-bs-target="#modalSach">
                <i class="fas fa-book"></i>Thêm Sách
            </button>
        </div>

        <asp:GridView ID="gvSach" runat="server" CssClass="table table-bordered table-striped"
            AutoGenerateColumns="False" DataKeyNames="MaSach"
            AllowPaging="true" PageSize="10"
            OnPageIndexChanging="gvSach_PageIndexChanging"
            OnRowCommand="gvSach_RowCommand">
            <Columns>
                <asp:BoundField DataField="MaSach" HeaderText="Mã Sách" ReadOnly="true" />
                <asp:BoundField DataField="TenSach" HeaderText="Tên Sách" />
                <asp:BoundField DataField="TenTacGia" HeaderText="Tác Giả" />
                <asp:BoundField DataField="TenTheLoai" HeaderText="Thể Loại" />
                <asp:BoundField DataField="TenNXB" HeaderText="NXB" />
                <asp:BoundField DataField="NamXuatBan" HeaderText="Năm XB" />
                <asp:BoundField DataField="SoLuong" HeaderText="Số Lượng" />
                <asp:BoundField DataField="NgayThem" HeaderText="Ngày Thêm" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Hành Động">
                    <HeaderStyle Width="180px" />
                    <ItemTemplate>
                        <asp:LinkButton ID="btnSua" runat="server"
                            CommandName="Sua" CommandArgument='<%# Eval("MaSach") %>'
                            CssClass="btn btn-warning btn-sm me-1">
                            <i class="fas fa-edit"></i> Sửa
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnXoa" runat="server"
                            CommandName="Xoa" CommandArgument='<%# Eval("MaSach") %>'
                            CssClass="btn btn-danger btn-sm"
                            OnClientClick="return confirm('Bạn có chắc muốn xóa sách này?');">
                            <i class="fas fa-trash"></i> Xóa
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Modal thêm/sửa sách -->
    <!-- Modal thêm/sửa sách -->
    <div class="modal fade" id="modalSach" tabindex="-1" aria-labelledby="modalSachLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="modalSachLabel">Thông Tin Sách</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hdMaSach" runat="server" />

                    <div class="mb-3">
                        <label class="form-label">Tên Sách</label>
                        <asp:TextBox ID="txtTenSach" runat="server" CssClass="form-control" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Tác Giả</label>
                        <asp:DropDownList ID="ddlTacGia" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Thể Loại</label>
                        <asp:DropDownList ID="ddlTheLoai" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Nhà Xuất Bản</label>
                        <asp:DropDownList ID="ddlNXB" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Năm Xuất Bản</label>
                        <asp:TextBox ID="txtNamXB" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Số Trang</label>
                        <asp:TextBox ID="txtSoTrang" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Giá</label>
                        <asp:TextBox ID="txtGia" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Số Lượng</label>
                        <asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Mô Tả</label>
                        <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnLuuSach" runat="server" CssClass="btn btn-success" Text="Lưu" OnClick="btnLuuSach_Click" />
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Đóng</button>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
