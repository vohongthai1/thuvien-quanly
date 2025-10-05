<%@ Page Title="Đăng Ký Tài Khoản" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="ThuVienDTU.DangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-6">
            <div class="card p-4">
                <h3 class="card-title text-center mb-4">Đăng Ký Tài Khoản Độc Giả</h3>
                
                <div class="mb-3">
                    <asp:Label ID="lblHoTen" runat="server" Text="Họ và Tên"></asp:Label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" ControlToValidate="txtHoTen" ErrorMessage="Vui lòng nhập Họ Tên." ForeColor="Red"></asp:RequiredFieldValidator>
                </div>
                
                <div class="mb-3">
                    <asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập Email." ForeColor="Red"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Email không hợp lệ." ForeColor="Red"></asp:RegularExpressionValidator>
                </div>
                
                <div class="mb-3">
                    <asp:Label ID="lblMatKhau" runat="server" Text="Mật Khẩu"></asp:Label>
                    <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvMatKhau" runat="server" ControlToValidate="txtMatKhau" ErrorMessage="Vui lòng nhập Mật Khẩu." ForeColor="Red"></asp:RequiredFieldValidator>
                </div>
                
                <div class="mb-3">
                    <asp:Label ID="lblXacNhanMatKhau" runat="server" Text="Xác Nhận Mật Khẩu"></asp:Label>
                    <asp:TextBox ID="txtXacNhanMatKhau" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                    <asp:CompareValidator ID="cvMatKhau" runat="server" ControlToCompare="txtMatKhau" ControlToValidate="txtXacNhanMatKhau" ErrorMessage="Mật khẩu xác nhận không khớp." ForeColor="Red"></asp:CompareValidator>
                </div>

                <asp:Button ID="btnDangKy" runat="server" Text="Đăng Ký" CssClass="btn btn-primary w-100 mt-3" OnClick="btnDangKy_Click" />

                <div class="text-center mt-3">
                    <p>Đã có tài khoản? <a href="DangNhap.aspx">Đăng Nhập</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>