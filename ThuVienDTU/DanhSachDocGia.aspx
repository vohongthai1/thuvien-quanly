<%@ Page Title="Danh Sách Độc Giả" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanhSachDocGia.aspx.cs" Inherits="ThuVienDTU.DanhSachDocGia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .content-wrapper {
            background: white;
            border-radius: 10px;
            padding: 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .page-title {
            font-size: 2rem;
            font-weight: 600;
            color: #333;
            margin-bottom: 30px;
        }
        
        .search-box {
            display: flex;
            gap: 10px;
            margin-bottom: 20px;
        }
        
        .btn-search {
            background: #007bff;
            color: white;
            border: none;
            padding: 10px 25px;
            border-radius: 5px;
        }
        
        .btn-add {
            background: #28a745;
            color: white;
            border: none;
            padding: 10px 25px;
            border-radius: 5px;
        }
        
        .data-table thead {
            background-color: #667eea;
            color: white;
        }
        
        .data-table th {
            padding: 12px;
            text-align: center;
        }
        
        .data-table td {
            padding: 10px;
            vertical-align: middle;
        }
        
        .data-table tbody tr:hover {
            background-color: #f8f9fa;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper">
        <h1 class="page-title">
            <i class="fas fa-users"></i> Danh Sách Độc Giả
        </h1>
        
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                         placeholder="Nhập tên độc giả hoặc email để tìm kiếm"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" 
                        CssClass="btn-search" OnClick="btnSearch_Click" />
            <asp:Button ID="btnThemMoi" runat="server" Text="+ Thêm Độc Giả" 
                        CssClass="btn-add" OnClick="btnThemMoi_Click" />
        </div>

        <asp:GridView ID="gvDocGia" runat="server" 
            CssClass="data-table table table-striped table-hover" 
            AutoGenerateColumns="False" 
            DataKeyNames="MaDocGia"
            AllowPaging="True" 
            PageSize="10"
            GridLines="None"
            OnPageIndexChanging="gvDocGia_PageIndexChanging"
            OnRowEditing="gvDocGia_RowEditing"
            OnRowDeleting="gvDocGia_RowDeleting"
            EmptyDataText="Chưa có dữ liệu">
            <Columns>
                <asp:BoundField DataField="MaDocGia" HeaderText="Mã">
                    <ItemStyle Width="80px" HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="HoTen" HeaderText="Họ Tên">
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="Email" HeaderText="Email">
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="SoDienThoai" HeaderText="SĐT">
                    <ItemStyle Width="120px" HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="DiaChi" HeaderText="Địa Chỉ">
                    <ItemStyle HorizontalAlign="Left" />
                </asp:BoundField>
                <asp:BoundField DataField="NgaySinh" HeaderText="Ngày Sinh" DataFormatString="{0:dd/MM/yyyy}">
                    <ItemStyle Width="110px" HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="GioiTinh" HeaderText="Giới Tính">
                    <ItemStyle Width="90px" HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Thao Tác">
                    <ItemStyle Width="150px" HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:LinkButton ID="btnSua" runat="server" CommandName="Edit" 
                            CssClass="btn btn-sm btn-warning me-1">
                            <i class="fas fa-edit"></i> Sửa
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnXoa" runat="server" CommandName="Delete" 
                            CssClass="btn btn-sm btn-danger"
                            OnClientClick="return confirm('Bạn có chắc muốn xóa độc giả này?');">
                            <i class="fas fa-trash"></i> Xóa
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pagination justify-content-center mt-3" />
        </asp:GridView>
    </div>

    <!-- Form Thêm/Sửa -->
    <asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="content-wrapper mt-4">
        <h4>
            <asp:Label ID="lblTieuDeForm" runat="server" Text="Thêm Độc Giả Mới"></asp:Label>
        </h4>
        <hr />
        
        <asp:HiddenField ID="hfMaDocGia" runat="server" />
        
        <div class="row">
            <div class="col-md-6 mb-3">
                <label class="form-label">Họ Tên <span class="text-danger">*</span></label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" 
                             placeholder="Nhập họ tên"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvHoTen" runat="server" 
                    ControlToValidate="txtHoTen" ErrorMessage="Vui lòng nhập họ tên"
                    CssClass="text-danger" Display="Dynamic" ValidationGroup="DocGia" />
            </div>
            <div class="col-md-6 mb-3">
                <label class="form-label">Email <span class="text-danger">*</span></label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" 
                             placeholder="Nhập email" TextMode="Email"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                    ControlToValidate="txtEmail" ErrorMessage="Vui lòng nhập email"
                    CssClass="text-danger" Display="Dynamic" ValidationGroup="DocGia" />
            </div>
        </div>
        
        <div class="row">
            <div class="col-md-6 mb-3">
                <label class="form-label">Số Điện Thoại</label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" 
                             placeholder="Nhập số điện thoại"></asp:TextBox>
            </div>
            <div class="col-md-6 mb-3">
                <label class="form-label">Giới Tính</label>
                <asp:DropDownList ID="ddlGioiTinh" runat="server" CssClass="form-select">
                    <asp:ListItem Value="Nam">Nam</asp:ListItem>
                    <asp:ListItem Value="Nữ">Nữ</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        
        <div class="row">
            <div class="col-md-6 mb-3">
                <label class="form-label">Ngày Sinh</label>
                <asp:TextBox ID="txtNgaySinh" runat="server" CssClass="form-control" 
                             TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-6 mb-3">
                <label class="form-label">Địa Chỉ</label>
                <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" 
                             placeholder="Nhập địa chỉ"></asp:TextBox>
            </div>
        </div>
        
        <div class="mt-3">
            <asp:Button ID="btnLuu" runat="server" Text="Lưu" 
                        CssClass="btn btn-primary" OnClick="btnLuu_Click"
                        ValidationGroup="DocGia" />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy" 
                        CssClass="btn btn-secondary ms-2" OnClick="btnHuy_Click"
                        CausesValidation="false" />
        </div>
    </asp:Panel>
</asp:Content>