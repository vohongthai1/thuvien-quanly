<%@ Page Title="Quản Lý Thông Tin Cá Nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuanLyThongTinCaNhan.aspx.cs" Inherits="ThuVienDTU.QuanLyThongTinCaNhan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-8">
            <div class="card shadow-sm p-4">
                <h3 class="card-title text-center mb-4">Quản Lý Thông Tin Cá Nhân</h3>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-center mb-3"></asp:Label>

                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <asp:Label Text="Họ và Tên (*)" runat="server" AssociatedControlID="txtHoTen"></asp:Label>
                            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHoTen" 
                                ErrorMessage="Vui lòng nhập họ tên." CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        
                        <div class="mb-3">
                            <asp:Label Text="Email" runat="server" AssociatedControlID="txtEmail"></asp:Label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="True"></asp:TextBox>
                            <small class="form-text text-muted">Email không thể thay đổi.</small>
                        </div>

                        <div class="mb-3">
                            <asp:Label Text="Ngày Sinh" runat="server" AssociatedControlID="txtNgaySinh"></asp:Label>
                            <asp:TextBox ID="txtNgaySinh" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="col-md-6">
                        <div class="mb-3">
                            <asp:Label Text="Giới Tính" runat="server" AssociatedControlID="ddlGioiTinh"></asp:Label>
                            <asp:DropDownList ID="ddlGioiTinh" runat="server" CssClass="form-control">
                                <asp:ListItem Text="-- Chọn --" Value=""></asp:ListItem>
                                <asp:ListItem Text="Nam" Value="Nam"></asp:ListItem>
                                <asp:ListItem Text="Nữ" Value="Nữ"></asp:ListItem>
                                <asp:ListItem Text="Khác" Value="Khác"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <asp:Label Text="Số Điện Thoại" runat="server" AssociatedControlID="txtSoDienThoai"></asp:Label>
                            <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" TextMode="Phone"></asp:TextBox>
                            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtSoDienThoai" 
                                ValidationExpression="^\d{10,12}$" ErrorMessage="SĐT không hợp lệ (10-12 số)." CssClass="text-danger" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>

                        <div class="mb-3">
                            <asp:Label Text="Địa Chỉ" runat="server" AssociatedControlID="txtDiaChi"></asp:Label>
                            <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="d-grid gap-2 d-md-flex justify-content-md-center mt-4">
                    <asp:Button ID="btnCapNhat" runat="server" Text="Cập Nhật Thông Tin" 
                                CssClass="btn btn-primary" OnClick="btnCapNhat_Click" />
                    
                    <asp:Button ID="btnDoiMatKhau" runat="server" Text="Đổi Mật Khẩu" 
                                CssClass="btn btn-secondary" OnClick="btnDoiMatKhau_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>