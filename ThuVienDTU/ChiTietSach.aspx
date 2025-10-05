<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietSach.aspx.cs" Inherits="ThuVienDTU.ChiTietSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row pt-4">
        <div class="col-md-4">
            <div class="card book-detail-image-card">
                <asp:Image ID="imgSach" runat="server" CssClass="img-fluid rounded" 
                           ImageUrl="images/books/default.jpg" />
                <div class="text-center mt-3">
                    <asp:Label ID="lblTrangThai" runat="server"></asp:Label>
                </div>
            </div>
        </div>
        
        <div class="col-md-8">
            <div class="book-detail-info">
                <h1 class="mb-3">
                    <asp:Label ID="lblTenSach" runat="server"></asp:Label>
                </h1>

                <table class="table table-borderless detail-table">
                    <tr>
                        <th style="width: 150px;">Tác Giả:</th>
                        <td><asp:Label ID="lblTenTacGia" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <th>Thể Loại:</th>
                        <td><asp:Label ID="lblTenTheLoai" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <th>NXB:</th>
                        <td><asp:Label ID="lblTenNXB" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <th>Năm XB:</th>
                        <td><asp:Label ID="lblNamXuatBan" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <th>Số Trang:</th>
                        <td><asp:Label ID="lblSoTrang" runat="server"></asp:Label></td>
                    </tr>
                    <tr>
                        <th>Giá Bán:</th>
                        <td><strong class="text-danger"><asp:Label ID="lblGia" runat="server"></asp:Label></strong></td>
                    </tr>
                    <tr>
                        <th>Số Lượng:</th>
                        <td><asp:Label ID="lblSoLuong" runat="server"></asp:Label></td>
                    </tr>
                </table>

                <div class="mt-4">
                    <h5>Mô Tả Sách</h5>
                    <asp:Label ID="lblMoTa" runat="server" CssClass="text-muted"></asp:Label>
                </div>

                <asp:Button ID="btnMuonSach" runat="server" Text="Mượn Sách" 
                            CssClass="btn btn-primary btn-lg mt-4" 
                            OnClick="btnMuonSach_Click" />
                
                <a href="javascript:history.back()" class="btn btn-secondary btn-lg mt-4 ms-2">
                    <i class="fas fa-arrow-left me-1"></i> Quay Lại
                </a>
            </div>
        </div>
    </div>
</asp:Content>
