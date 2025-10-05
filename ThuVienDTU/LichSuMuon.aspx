<%@ Page Title="Lịch Sử Mượn Sách" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LichSuMuon.aspx.cs" Inherits="ThuVienDTU.LichSuMuon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .section-title {
            color: #667eea;
            border-bottom: 3px solid #667eea;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }

        .info-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 15px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
        }

        .stat-box {
            background: white;
            border-radius: 10px;
            padding: 20px;
            text-align: center;
            margin-bottom: 20px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            transition: transform 0.3s;
        }

        .stat-box:hover {
            transform: translateY(-5px);
        }

        .stat-number {
            font-size: 2.5rem;
            font-weight: bold;
            color: #667eea;
        }

        .stat-label {
            color: #666;
            font-size: 0.9rem;
            margin-top: 5px;
        }

        .filter-card {
            background: #f8f9fa;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 20px;
        }

        .badge {
            font-size: 0.85rem;
            padding: 5px 10px;
        }

        .table-hover tbody tr:hover {
            background-color: #f5f5f5;
        }

        .action-buttons .btn {
            margin-right: 5px;
            padding: 5px 10px;
            font-size: 0.85rem;
        }

        .alert-info {
            border-left: 4px solid #17a2b8;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <h2 class="section-title">
            <i class="fas fa-history me-2"></i>Lịch Sử Mượn Sách
        </h2>

        <!-- Thông tin độc giả -->
        <div class="info-card">
            <div class="row align-items-center">
                <div class="col-md-8">
                    <h4><i class="fas fa-user-circle me-2"></i>Thông Tin Độc Giả</h4>
                    <p class="mb-1">
                        <strong>Họ tên:</strong> <asp:Label ID="lblHoTen" runat="server"></asp:Label>
                    </p>
                    <p class="mb-1">
                        <strong>Email:</strong> <asp:Label ID="lblEmail" runat="server"></asp:Label>
                    </p>
                    <p class="mb-0">
                        <strong>Số điện thoại:</strong> <asp:Label ID="lblSoDienThoai" runat="server"></asp:Label>
                    </p>
                </div>
                <div class="col-md-4 text-end">
                    <asp:Button ID="btnLamMoi" runat="server" Text="🔄 Làm mới" 
                                CssClass="btn btn-light" OnClick="btnLamMoi_Click" />
                </div>
            </div>
        </div>

        <!-- Thống kê tổng quan -->
        <div class="row">
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number">
                        <asp:Label ID="lblTongPhieu" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-file-alt me-1"></i>Tổng phiếu
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number text-warning">
                        <asp:Label ID="lblChoDuyet" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-clock me-1"></i>Chờ duyệt
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number text-primary">
                        <asp:Label ID="lblDangMuon" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-book-reader me-1"></i>Đang mượn
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number text-success">
                        <asp:Label ID="lblDaTra" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-check-circle me-1"></i>Đã trả
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number text-danger">
                        <asp:Label ID="lblQuaHan" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-exclamation-triangle me-1"></i>Quá hạn
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="stat-box">
                    <div class="stat-number text-info">
                        <asp:Label ID="lblTongSoPhieu" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="stat-label">
                        <i class="fas fa-list me-1"></i>Kết quả lọc
                    </div>
                </div>
            </div>
        </div>

        <!-- Bộ lọc và tìm kiếm -->
        <div class="filter-card">
            <div class="row align-items-end">
                <div class="col-md-4">
                    <label class="form-label">
                        <i class="fas fa-filter me-1"></i>Lọc theo trạng thái
                    </label>
                    <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="form-select"
                                      AutoPostBack="true" OnSelectedIndexChanged="ddlLocTrangThai_SelectedIndexChanged">
                        <asp:ListItem Value="Tất cả">Tất cả</asp:ListItem>
                        <asp:ListItem Value="Chờ duyệt">Chờ duyệt</asp:ListItem>
                        <asp:ListItem Value="Đang mượn">Đang mượn</asp:ListItem>
                        <asp:ListItem Value="Đã trả">Đã trả</asp:ListItem>
                        <asp:ListItem Value="Quá hạn">Quá hạn</asp:ListItem>
                        <asp:ListItem Value="Đã hủy">Đã hủy</asp:ListItem>
                    </asp:DropDownList>
                </div>
                
                <div class="col-md-6">
                    <label class="form-label">
                        <i class="fas fa-search me-1"></i>Tìm kiếm theo tên sách
                    </label>
                    <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control"
                                 placeholder="Nhập tên sách cần tìm..."></asp:TextBox>
                </div>
                
                <div class="col-md-2">
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm"
                                CssClass="btn btn-primary w-100" OnClick="btnTimKiem_Click" />
                </div>
            </div>
        </div>

        <!-- GridView Lịch Sử Mượn -->
        <div class="card shadow-sm">
            <div class="card-body">
                <asp:GridView ID="gvLichSuMuon" runat="server"
                              CssClass="table table-hover table-bordered"
                              AutoGenerateColumns="False"
                              AllowPaging="True"
                              PageSize="10"
                              OnPageIndexChanging="gvLichSuMuon_PageIndexChanging"
                              OnRowCommand="gvLichSuMuon_RowCommand"
                              OnRowDataBound="gvLichSuMuon_RowDataBound"
                              EmptyDataText="Bạn chưa có lịch sử mượn sách nào!">
                    <Columns>
                        <asp:BoundField DataField="MaPhieuMuon" HeaderText="Mã Phiếu"
                                        ItemStyle-CssClass="text-center" ItemStyle-Width="80px" />
                        
                        <asp:TemplateField HeaderText="Sách Mượn">
                            <ItemTemplate>
                                <strong>
                                    <span class="badge bg-info me-2"><%# Eval("SoSachMuon") %> cuốn</span>
                                </strong>
                                <br />
                                <small><%# Eval("DanhSachSach") %></small>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Ngày Mượn">
                            <ItemTemplate>
                                <%# Convert.ToDateTime(Eval("NgayMuon")).ToString("dd/MM/yyyy HH:mm") %>
                            </ItemTemplate>
                            <ItemStyle CssClass="text-center" Width="130px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Ngày Hẹn Trả">
                            <ItemTemplate>
                                <%# Convert.ToDateTime(Eval("NgayHenTra")).ToString("dd/MM/yyyy") %>
                            </ItemTemplate>
                            <ItemStyle CssClass="text-center" Width="110px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Ngày Trả">
                            <ItemTemplate>
                                <%# Eval("NgayTraThucTe") != DBNull.Value ? 
                                    Convert.ToDateTime(Eval("NgayTraThucTe")).ToString("dd/MM/yyyy") : 
                                    "<span class='text-muted'>Chưa trả</span>" %>
                            </ItemTemplate>
                            <ItemStyle CssClass="text-center" Width="110px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Trạng Thái">
                            <ItemTemplate>
                                <asp:Label ID="lblTrangThai" runat="server"></asp:Label>
                                <br />
                                <asp:Label ID="lblCanhBao" runat="server" Visible="false"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="text-center" Width="130px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Ghi Chú">
                            <ItemTemplate>
                                <small class="text-muted"><%# Eval("GhiChu") %></small>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Thao Tác" ItemStyle-CssClass="text-center" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <div class="action-buttons">
                                    <asp:LinkButton ID="btnXemChiTiet" runat="server"
                                                    CssClass="btn btn-sm btn-info"
                                                    CommandName="XemChiTiet"
                                                    CommandArgument='<%# Eval("MaPhieuMuon") %>'
                                                    ToolTip="Xem chi tiết">
                                        <i class="fas fa-eye"></i> Chi tiết
                                    </asp:LinkButton>
                                    
                                    <asp:LinkButton ID="btnHuy" runat="server"
                                                    CssClass="btn btn-sm btn-danger"
                                                    CommandName="HuyPhieu"
                                                    CommandArgument='<%# Eval("MaPhieuMuon") %>'
                                                    ToolTip="Hủy yêu cầu"
                                                    OnClientClick="return confirm('Bạn có chắc muốn hủy yêu cầu này?');"
                                                    Visible="false">
                                        <i class="fas fa-times"></i> Hủy
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    
                    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
                    <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" />
                </asp:GridView>
            </div>
        </div>

        <!-- Hướng dẫn và thông báo -->
        <div class="row mt-4">
            <div class="col-md-6">
                <div class="alert alert-info" role="alert">
                    <h6><i class="fas fa-info-circle me-2"></i>Ý nghĩa trạng thái:</h6>
                    <ul class="mb-0">
                        <li><span class="badge bg-warning text-dark">Chờ duyệt</span> - Yêu cầu đang chờ Thủ Thư xác nhận</li>
                        <li><span class="badge bg-primary">Đang mượn</span> - Bạn đang mượn sách, cần trả đúng hạn</li>
                        <li><span class="badge bg-success">Đã trả</span> - Bạn đã trả sách thành công</li>
                        <li><span class="badge bg-danger">Quá hạn</span> - Đã quá ngày hẹn trả, cần trả ngay</li>
                        <li><span class="badge bg-secondary">Đã hủy</span> - Yêu cầu đã bị hủy</li>
                    </ul>
                </div>
            </div>
            
            <div class="col-md-6">
                <div class="alert alert-warning" role="alert">
                    <h6><i class="fas fa-exclamation-triangle me-2"></i>Lưu ý quan trọng:</h6>
                    <ul class="mb-0">
                        <li>Bạn chỉ có thể <strong>hủy</strong> yêu cầu ở trạng thái <strong>Chờ duyệt</strong></li>
                        <li>Khi phiếu mượn đã được duyệt, vui lòng đến thư viện nhận sách</li>
                        <li>Nhớ trả sách đúng hạn để tránh bị phạt</li>
                        <li>Nếu muốn gia hạn, liên hệ Thủ Thư trước ngày hẹn trả</li>
                    </ul>
                </div>
            </div>
        </div>

        <!-- Các liên kết hữu ích -->
        <div class="card mt-4">
            <div class="card-header bg-primary text-white">
                <h5 class="mb-0"><i class="fas fa-link me-2"></i>Các Chức Năng Khác</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-4">
                        <a href="DanhSachSach.aspx" class="btn btn-outline-primary w-100 mb-2">
                            <i class="fas fa-book me-2"></i>Xem Danh Sách Sách
                        </a>
                    </div>
                    <div class="col-md-4">
                        <a href="QuanLyThongTinCaNhan.aspx" class="btn btn-outline-success w-100 mb-2">
                            <i class="fas fa-user-edit me-2"></i>Cập Nhật Thông Tin
                        </a>
                    </div>
                    <div class="col-md-4">
                        <a href="TrangChu.aspx" class="btn btn-outline-info w-100 mb-2">
                            <i class="fas fa-home me-2"></i>Về Trang Chủ
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        // Tự động cập nhật sau khi thực hiện thao tác
        window.onload = function () {
            // Highlight row khi hover
            const rows = document.querySelectorAll('table tbody tr');
            rows.forEach(row => {
                row.addEventListener('mouseenter', function () {
                    this.style.backgroundColor = '#f0f0f0';
                });
                row.addEventListener('mouseleave', function () {
                    this.style.backgroundColor = '';
                });
            });
        };

        // Xác nhận trước khi hủy
        function confirmCancel() {
            return confirm('Bạn có chắc chắn muốn hủy yêu cầu mượn sách này?\n\nLưu ý: Chỉ có thể hủy phiếu ở trạng thái Chờ duyệt.');
        }
    </script>
</asp:Content>