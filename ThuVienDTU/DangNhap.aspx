<%@ Page Title="Đăng Nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="ThuVienDTU.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Nếu cần CSS/JS riêng thì thêm ở đây -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-5">
            <div class="card p-4 shadow-sm">
                <h3 class="card-title text-center mb-4">Đăng Nhập Tài Khoản</h3>
                
                <!-- Thông báo lỗi/thành công -->
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger text-center d-block mb-3"></asp:Label>
                
                <!-- Email -->
                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" AssociatedControlID="txtEmail" Text="Email"></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" 
                                 TextMode="Email" placeholder="Nhập Email"></asp:TextBox>
                </div>
                
                <!-- Mật khẩu -->
                <div class="mb-3">
                    <asp:Label ID="Label2" runat="server" AssociatedControlID="txtMatKhau" Text="Mật Khẩu"></asp:Label>
                    <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" 
                                 TextMode="Password" placeholder="Nhập Mật khẩu"></asp:TextBox>
                </div>

                <!-- Nút đăng nhập -->
                <asp:Button ID="btnDangNhap" runat="server" Text="Đăng Nhập" 
                            CssClass="btn btn-primary w-100 mt-3" OnClick="btnDangNhap_Click" />

                <!-- Link đăng ký -->
                <div class="text-center mt-3">
                    <p>Chưa có tài khoản? 
                        <a href='<%= ResolveUrl("~/DangKy.aspx") %>'>Đăng Ký Ngay</a>
                    </p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
