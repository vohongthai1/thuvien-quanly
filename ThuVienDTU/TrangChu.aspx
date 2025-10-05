<%@ Page Title="Trang Chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="ThuVienDTU.TrangChu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/css_trangchu.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Hero Section -->
    <div class="hero-section">
        <div class="container">
            <h1 class="display-4">Chào Mừng Đến Thư Viện DTU</h1>
            <p class="lead">Khám phá kho tàng tri thức với hàng nghìn đầu sách phong phú</p>
            
            <!-- Search Box -->
            <div class="search-box">
                <div class="input-group">
                    <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control form-control-lg" 
                                placeholder="Tìm kiếm sách, tác giả, thể loại..."></asp:TextBox>
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tìm Kiếm" CssClass="btn btn-warning btn-lg" 
                               OnClick="btnTimKiem_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Stats Section -->
    <div class="row mb-5">
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number">
                    <asp:Label ID="lblTongSach" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Tổng Số Sách</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number">
                    <asp:Label ID="lblDocGia" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Độc Giả</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number">
                    <asp:Label ID="lblSachMuon" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Đang Mượn</div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stats-card">
                <div class="stats-number">
                    <asp:Label ID="lblTheLoai" runat="server" Text="0"></asp:Label>
                </div>
                <div class="stats-label">Thể Loại</div>
            </div>
        </div>
    </div>

    <!-- Featured Books Section -->
    <h2 class="section-title">Sách Mới Nhất</h2>
    <div class="row">
        <asp:Repeater ID="rptSachMoi" runat="server">
            <ItemTemplate>
                <div class="col-md-3">
                    <div class="card book-card">
                        <div style="position: relative;">
                            <img src='<%# "images/books/" + Eval("HinhAnh") %>' 
                                 alt='<%# Eval("TenSach") %>' 
                                 class="book-image"
                                 onerror="this.src='images/books/default.jpg';" />
                            <span class='<%# Convert.ToInt32(Eval("SoLuong")) > 0 ? "book-status status-available" : "book-status status-unavailable" %>'>
                                <%# Convert.ToInt32(Eval("SoLuong")) > 0 ? "Còn sách" : "Hết sách" %>
                            </span>
                        </div>
                        <div class="card-body">
                            <h5 class="card-title"><%# Eval("TenSach") %></h5>
                            <p class="card-text">
                                <small class="text-muted">
                                    <i class="fas fa-user"></i> <%# Eval("TenTacGia") %><br />
                                    <i class="fas fa-tag"></i> <%# Eval("TenTheLoai") %><br />
                                    <i class="fas fa-calendar"></i> <%# Eval("NamXuatBan") %>
                                </small>
                            </p>
                            <div class="d-flex justify-content-between align-items-center">
                                <span class="book-price"><%# String.Format("{0:N0} VNĐ", Eval("Gia")) %></span>
                                <small class="text-muted">Còn: <%# Eval("SoLuong") %></small>
                            </div>
                            <asp:Button ID="btnXemChiTiet" 
            runat="server" 
            Text="Xem Chi Tiết" 
            CssClass="btn btn-primary btn-sm mt-2 w-100" 
            CommandName="XemChiTiet" 
            CommandArgument='<%# Eval("MaSach") %>' 
            OnCommand="btnXemChiTiet_Command" />

                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Popular Books Section -->
    <h2 class="section-title mt-5">Sách Phổ Biến</h2>
    <div class="row">
        <asp:Repeater ID="rptSachPhoBien" runat="server">
            <ItemTemplate>
                <div class="col-md-4 mb-4">
                    <div class="card">
                        <div class="row g-0">
                            <div class="col-md-4">
                                <img src='<%# "images/books/" + Eval("HinhAnh") %>' 
                                     alt='<%# Eval("TenSach") %>' 
                                     class="img-fluid rounded-start h-100"
                                     style="object-fit: cover;"
                                     onerror="this.src='images/books/default.jpg';" />
                            </div>
                            <div class="col-md-8">
                                <div class="card-body">
                                    <h6 class="card-title"><%# Eval("TenSach") %></h6>
                                    <p class="card-text">
                                        <small class="text-muted">
                                            <%# Eval("TenTacGia") %> - <%# Eval("NamXuatBan") %>
                                        </small>
                                    </p>
                                    <span class="badge bg-success">Còn <%# Eval("SoLuong") %> cuốn</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Quick Actions -->
    <div class="row mt-5">
        <div class="col-md-12">
            <h2 class="section-title">Thao Tác Nhanh</h2>
        </div>
        <div class="col-md-3">
            <div class="card text-center p-4">
                <i class="fas fa-book-open fa-3x text-primary mb-3"></i>
                <h5>Mượn Sách</h5>
                <p class="text-muted">Thực hiện mượn sách cho độc giả</p>
                <a href="MuonSach.aspx" class="btn btn-primary">Mượn Ngay</a>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-center p-4">
                <i class="fas fa-undo fa-3x text-success mb-3"></i>
                <h5>Trả Sách</h5>
                <p class="text-muted">Thực hiện trả sách</p>
                <a href="TraSach.aspx" class="btn btn-success">Trả Ngay</a>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-center p-4">
                <i class="fas fa-user-plus fa-3x text-info mb-3"></i>
                <h5>Đăng Ký</h5>
                <p class="text-muted">Đăng ký thành viên mới</p>
                <a href="DangKy.aspx" class="btn btn-info">Đăng Ký</a>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-center p-4">
                <i class="fas fa-chart-bar fa-3x text-warning mb-3"></i>
                <h5>Thống Kê</h5>
                <p class="text-muted">Xem báo cáo thống kê</p>
                <a href="ThongKe.aspx" class="btn btn-warning">Xem Ngay</a>
            </div>
        </div>
    </div>
</asp:Content>