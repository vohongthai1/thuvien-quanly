<%@ Page Title="Thống Kê & Báo Cáo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ThongKe.aspx.cs" Inherits="ThuVienDTU.ThongKe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .report-container {
            background: white;
            border-radius: 10px;
            padding: 30px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }

        .report-title {
            text-align: center;
            font-size: 1.8rem;
            font-weight: bold;
            color: #333;
            margin-bottom: 30px;
            text-transform: uppercase;
            letter-spacing: 2px;
        }

        .filter-row {
            display: flex;
            align-items: flex-end;
            gap: 15px;
            margin-bottom: 30px;
        }

        .filter-group {
            flex: 1;
        }

        .filter-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 500;
            color: #333;
        }

        .filter-group select,
        .filter-group input {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ddd;
            border-radius: 5px;
        }

        .btn-view {
            padding: 8px 25px;
            background: white;
            border: 2px solid #333;
            border-radius: 5px;
            cursor: pointer;
            font-weight: 500;
        }

        .btn-view:hover {
            background: #f8f9fa;
        }

        .data-table {
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }

        .data-table th,
        .data-table td {
            border: 1px solid #ddd;
            padding: 12px;
            text-align: center;
        }

        .data-table th {
            background: #f8f9fa;
            font-weight: 600;
            color: #333;
        }

        .data-table tr:hover {
            background: #f8f9fa;
        }

        .export-buttons {
            text-align: right;
            margin-top: 20px;
        }

        .btn-export {
            padding: 8px 20px;
            margin-left: 10px;
            border: 2px solid #333;
            background: white;
            border-radius: 5px;
            cursor: pointer;
            font-weight: 500;
        }

        .btn-export:hover {
            background: #f8f9fa;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="report-container">
        <h2 class="report-title">THỐNG KÊ & BÁO CÁO</h2>

        <div class="filter-row">
            <div class="filter-group" style="flex: 2;">
                <label>Chọn loại báo cáo:</label>
                <asp:DropDownList ID="ddlLoaiBaoCao" runat="server" CssClass="form-select">
                    <asp:ListItem Value="muon_theo_ngay" Selected="True">Báo cáo mượn sách theo ngày</asp:ListItem>
                    <asp:ListItem Value="tra_theo_ngay">Báo cáo trả sách theo ngày</asp:ListItem>
                    <asp:ListItem Value="sach_muon_nhieu">Sách được mượn nhiều nhất</asp:ListItem>
                    <asp:ListItem Value="doc_gia_tich_cuc">Độc giả tích cực nhất</asp:ListItem>
                    <asp:ListItem Value="sach_qua_han">Sách quá hạn chưa trả</asp:ListItem>
                    <asp:ListItem Value="theo_the_loai">Thống kê theo thể loại</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="filter-group">
                <asp:Button ID="btnXemBaoCao" runat="server" Text="Xem báo cáo" 
                    CssClass="btn-view" OnClick="btnXemBaoCao_Click" />
            </div>
        </div>

        <asp:GridView ID="gvBaoCao" runat="server" CssClass="data-table" 
            AutoGenerateColumns="True" EmptyDataText="Không có dữ liệu">
            <HeaderStyle BackColor="#f8f9fa" ForeColor="#333" Font-Bold="True" />
            <RowStyle BackColor="White" />
        </asp:GridView>

        <div class="export-buttons">
            <asp:Button ID="btnXuatPDF" runat="server" Text="Xuất PDF" 
                CssClass="btn-export" OnClick="btnXuatPDF_Click" />
            <asp:Button ID="btnXuatExcel" runat="server" Text="Xuất Excel" 
                CssClass="btn-export" OnClick="btnXuatExcel_Click" />
        </div>

        <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="mt-3">
            <div id="divThongBao" runat="server" class="alert" role="alert">
                <asp:Label ID="lblThongBao" runat="server"></asp:Label>
            </div>
        </asp:Panel>
    </div>
</asp:Content>