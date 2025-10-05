<%@ Page Title="Quản Lý Thể Loại" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheLoaiSach.aspx.cs" Inherits="ThuVienDTU.TheLoaiSach" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card {
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        .card-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px;
            border-radius: 10px 10px 0 0;
        }
        .search-box {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid py-4">
        
        <!-- Tiêu đề -->
        <h2 class="mb-4">
            <i class="fas fa-layer-group me-2"></i>Quản Lý Thể Loại Sách
        </h2>

        <!-- Thông báo -->
        <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="alert alert-dismissible fade show">
            <asp:Label ID="lblThongBao" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- Tìm kiếm và Thêm mới -->
        <div class="search-box">
            <div class="row">
                <div class="col-md-8">
                    <label>Tìm kiếm thể loại:</label>
                    <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" 
                        placeholder="Nhập tên thể loại..."></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label>&nbsp;</label><br />
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" 
                        CssClass="btn btn-primary" OnClick="btnTimKiem_Click" />
                    <asp:Button ID="btnThemMoi" runat="server" Text="Thêm mới" 
                        CssClass="btn btn-success ms-2" OnClick="btnThemMoi_Click" />
                </div>
            </div>
        </div>

        <!-- Bảng dữ liệu -->
        <div class="card">
            <div class="card-header">
                <h5 class="mb-0">Danh Sách Thể Loại</h5>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvTheLoai" runat="server" CssClass="table table-striped table-hover"
                    AutoGenerateColumns="False" DataKeyNames="MaTheLoai"
                    OnRowEditing="gvTheLoai_RowEditing"
                    OnRowDeleting="gvTheLoai_RowDeleting"
                    EmptyDataText="Chưa có dữ liệu">
                    <Columns>
                        <asp:BoundField DataField="MaTheLoai" HeaderText="Mã" />
                        <asp:BoundField DataField="TenTheLoai" HeaderText="Tên Thể Loại" />
                        <asp:BoundField DataField="MoTa" HeaderText="Mô Tả" />
                        
                        <asp:TemplateField HeaderText="Thao Tác">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSua" runat="server" CommandName="Edit" 
                                    CssClass="btn btn-sm btn-warning">
                                    <i class="fas fa-edit"></i> Sửa
                                </asp:LinkButton>
                                
                                <asp:LinkButton ID="btnXoa" runat="server" CommandName="Delete" 
                                    CssClass="btn btn-sm btn-danger ms-1"
                                    OnClientClick="return confirm('Bạn có chắc muốn xóa?');">
                                    <i class="fas fa-trash"></i> Xóa
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle BackColor="#667eea" ForeColor="White" />
                </asp:GridView>
            </div>
        </div>

        <!-- Form Thêm/Sửa -->
        <asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="card mt-4">
            <div class="card-header">
                <h5 class="mb-0">
                    <asp:Label ID="lblTieuDeForm" runat="server" Text="Thêm Thể Loại Mới"></asp:Label>
                </h5>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfMaTheLoai" runat="server" />
                
                <div class="mb-3">
                    <label class="form-label">Tên Thể Loại <span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtTenTheLoai" runat="server" CssClass="form-control" 
                        placeholder="VD: Văn học, Khoa học..."></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvTenTheLoai" runat="server" 
                        ControlToValidate="txtTenTheLoai"
                        ErrorMessage="Vui lòng nhập tên thể loại" 
                        CssClass="text-danger" Display="Dynamic"
                        ValidationGroup="TheLoai"></asp:RequiredFieldValidator>
                </div>
                
                <div class="mb-3">
                    <label class="form-label">Mô Tả</label>
                    <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" 
                        TextMode="MultiLine" Rows="3"
                        placeholder="Nhập mô tả về thể loại..."></asp:TextBox>
                </div>
                
                <div>
                    <asp:Button ID="btnLuu" runat="server" Text="Lưu" 
                        CssClass="btn btn-primary" OnClick="btnLuu_Click"
                        ValidationGroup="TheLoai" />
                    <asp:Button ID="btnHuy" runat="server" Text="Hủy" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnHuy_Click" 
                        CausesValidation="false" />
                </div>
            </div>
        </asp:Panel>
        
        <!-- Debug Panel - Xóa sau khi test xong -->
        <asp:Panel ID="pnlDebug" runat="server" Visible="false" CssClass="card mt-4 border-danger">
            <div class="card-header bg-danger text-white">
                <h6 class="mb-0">Debug Information</h6>
            </div>
            <div class="card-body">
                <asp:Label ID="lblDebug" runat="server"></asp:Label>
            </div>
        </asp:Panel>

    </div>
</asp:Content>