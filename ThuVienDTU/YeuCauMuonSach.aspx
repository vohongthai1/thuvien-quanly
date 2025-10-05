<%@ Page Title="Yêu Cầu Mượn Sách" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="YeuCauMuonSach.aspx.cs" Inherits="ThuVienDTU.YeuCauMuonSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .book-request-image {
            width: 100%;
            height: 300px;
            object-fit: cover;
            border-radius: 8px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="section-title mb-4">Xác Nhận Yêu Cầu Mượn Sách</h2>

    <asp:Panel ID="pnlYeuCau" runat="server">
        <div class="card p-4">
            <div class="row">
                <div class="col-md-4 text-center">
                    <asp:Image ID="imgSach" runat="server" CssClass="book-request-image" ImageUrl="images/books/default.jpg" />
                </div>
                
                <div class="col-md-8">
                    <h4>Sách Yêu Cầu Mượn: <asp:Label ID="lblTenSach" runat="server" Font-Bold="true"></asp:Label></h4>
                    <hr />
                    
                    <dl class="row">
                        <dt class="col-sm-4">Tác Giả:</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblTacGia" runat="server"></asp:Label></dd>
                        
                        <dt class="col-sm-4">Trạng Thái Kho:</dt>
                        <dd class="col-sm-8"><asp:Label ID="lblTrangThaiSach" runat="server"></asp:Label> (Còn: <asp:Label ID="lblSoLuongTon" runat="server"></asp:Label> cuốn)</dd>
                        
                        <dt class="col-sm-4">Số Lượng Mượn:</dt>
                        <dd class="col-sm-8">1 cuốn</dd>
                    </dl>
                    
                    <hr />
                    
                    <div class="mb-3">
                        <label for="<%= txtNgayHenTra.ClientID %>" class="form-label">Ngày Hẹn Trả Dự Kiến</label>
                        <asp:TextBox ID="txtNgayHenTra" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>

                    <div class="mt-4">
                        <asp:Button ID="btnGuiYeuCau" runat="server" Text="Gửi Yêu Cầu Mượn" 
                                    CssClass="btn btn-primary btn-lg" OnClick="btnGuiYeuCau_Click" />
                        <a href="javascript:history.back()" class="btn btn-secondary btn-lg ms-2">Hủy Bỏ</a>
                    </div>
                    
                    <p class="text-muted mt-3">Yêu cầu sẽ được gửi tới Thủ Thư để kiểm tra và duyệt.</p>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>