<%@ Page Title="Danh Sách Phiếu Mượn" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanhSachMuon.aspx.cs" Inherits="ThuVienDTU.DanhSachMuon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .section-title {
            color: #667eea;
            border-bottom: 3px solid #667eea;
            padding-bottom: 10px;
            margin-bottom: 20px;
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

        .action-buttons .btn {
            margin-right: 5px;
            padding: 5px 10px;
            font-size: 0.85rem;
        }

        .stats-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 10px;
            padding: 15px;
            margin-bottom: 20px;
        }

        .table-hover tbody tr:hover {
            background-color: #f5f5f5;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <h2 class="section-title">
            <i class="fas fa-clipboard-list me-2"></i>Quản Lý Phiếu Mượn Sách
        </h2>

        <!-- Stats Card -->
        <div class="row">
            <div class="col-md-12">
                <div class="stats-card">
                    <h5><i class="fas fa-info-circle me-2"></i>Thông Tin</h5>
                    <asp:Label ID="lblTongSo" runat="server" Text="Tổng số: 0 yêu cầu"></asp:Label>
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
                        <asp:ListItem Value="Chờ duyệt" Selected="True">Chờ duyệt</asp:ListItem>
                        <asp:ListItem Value="Đang mượn">Đang mượn</asp:ListItem>
                        <asp:ListItem Value="Đã trả">Đã trả</asp:ListItem>
                        <asp:ListItem Value="Quá hạn">Quá hạn</asp:ListItem>
                        <asp:ListItem Value="Đã hủy">Đã hủy</asp:ListItem>
                    </asp:DropDownList>
                </div>
                
                <div class="col-md-6">
                    <label class="form-label">
                        <i class="fas fa-search me-1"></i>Tìm kiếm (Tên độc giả hoặc mã phiếu)
                    </label>
                    <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" 
                                 placeholder="Nhập tên độc giả hoặc mã phiếu..."></asp:TextBox>
                </div>
                
                <div class="col-md-2">
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" 
                                CssClass="btn btn-primary w-100" OnClick="btnTimKiem_Click" />
                </div>
            </div>
        </div>

        <!-- GridView Danh Sách Phiếu Mượn -->
        <div class="card shadow-sm">
            <div class="card-body">
                <asp:GridView ID="gvDanhSachMuon" runat="server" 
                              CssClass="table table-hover table-bordered" 
                              AutoGenerateColumns="False"
                              AllowPaging="True" 
                              PageSize="15"
                              OnPageIndexChanging="gvDanhSachMuon_PageIndexChanging"
                              OnRowCommand="gvDanhSachMuon_RowCommand"
                              OnRowDataBound="gvDanhSachMuon_RowDataBound"
                              EmptyDataText="Không có yêu cầu mượn sách nào!">
                    <Columns>
                        <asp:BoundField DataField="MaPhieuMuon" HeaderText="Mã Phiếu" 
                                        ItemStyle-CssClass="text-center" ItemStyle-Width="80px" />
                        
                        <asp:TemplateField HeaderText="Độc Giả">
                            <ItemTemplate>
                                <strong><%# Eval("TenDocGia") %></strong><br />
                                <small class="text-muted">
                                    <i class="fas fa-phone me-1"></i><%# Eval("SoDienThoai") %><br />
                                    <i class="fas fa-envelope me-1"></i><%# Eval("Email") %>
                                </small>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Sách Mượn">
                            <ItemTemplate>
                                <span class="badge bg-info"><%# Eval("SoSachMuon") %> cuốn</span><br />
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
                        
                        <asp:TemplateField HeaderText="Trạng Thái">
                            <ItemTemplate>
                                <asp:Label ID="lblTrangThai" runat="server"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="text-center" Width="120px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Thao Tác" ItemStyle-CssClass="text-center" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <div class="action-buttons">
                                    <asp:LinkButton ID="btnXemChiTiet" runat="server" 
                                                    CssClass="btn btn-sm btn-info" 
                                                    CommandName="XemChiTiet"
                                                    CommandArgument='<%# Eval("MaPhieuMuon") %>'
                                                    ToolTip="Xem chi tiết">
                                        <i class="fas fa-eye"></i>
                                    </asp:LinkButton>
                                    
                                    <asp:LinkButton ID="btnDuyet" runat="server" 
                                                    CssClass="btn btn-sm btn-success" 
                                                    CommandName="DuyetPhieu"
                                                    CommandArgument='<%# Eval("MaPhieuMuon") %>'
                                                    ToolTip="Duyệt phiếu"
                                                    OnClientClick="return confirm('Xác nhận duyệt phiếu mượn này?');">
                                        <i class="fas fa-check"></i>
                                    </asp:LinkButton>
                                    
                                    <asp:LinkButton ID="btnTuChoi" runat="server" 
                                                    CssClass="btn btn-sm btn-danger" 
                                                    CommandName="TuChoiPhieu"
                                                    CommandArgument='<%# Eval("MaPhieuMuon") %>'
                                                    ToolTip="Từ chối"
                                                    OnClientClick="return confirm('Xác nhận từ chối phiếu mượn này?');">
                                        <i class="fas fa-times"></i>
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

        <!-- Hướng dẫn -->
        <div class="alert alert-info mt-4" role="alert">
            <h6><i class="fas fa-info-circle me-2"></i>Hướng dẫn sử dụng:</h6>
            <ul class="mb-0">
                <li><strong>Chờ duyệt:</strong> Yêu cầu mới từ độc giả, cần Thủ Thư xác nhận</li>
                <li><strong>Đang mượn:</strong> Phiếu đã được duyệt, độc giả đang mượn sách</li>
                <li><strong>Đã trả:</strong> Độc giả đã trả sách thành công</li>
                <li><strong>Quá hạn:</strong> Phiếu mượn đã quá ngày hẹn trả</li>
                <li><strong>Đã hủy:</strong> Yêu cầu bị từ chối hoặc hủy bỏ</li>
            </ul>
        </div>
    </div>

    <script>
        // Tự động reload trang sau khi thực hiện thao tác
        function reloadPage() {
            setTimeout(function () {
                location.reload();
            }, 1000);
        }
    </script>
</asp:Content>