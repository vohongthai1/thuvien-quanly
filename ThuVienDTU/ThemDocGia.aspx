<%@ Page Title="Thêm Độc Giả" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ThemDocGia.aspx.cs" Inherits="ThuVienDTU.ThemDocGia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h2 class="mb-4">Thêm Độc Giả Mới</h2>

        <div class="mb-3">
            <label class="form-label">Họ Tên</label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label class="form-label">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        </div>

        <div class="mb-3">
            <label class="form-label">Số Điện Thoại</label>
            <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label class="form-label">Địa Chỉ</label>
            <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" />
        </div>

        <asp:Button ID="btnThem" runat="server" CssClass="btn btn-success" Text="Thêm Độc Giả" OnClick="btnThem_Click" />
        <a href="DanhSachDocGia.aspx" class="btn btn-secondary">Quay lại danh sách</a>

        <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger d-block mt-3"></asp:Label>
    </div>
</asp:Content>
