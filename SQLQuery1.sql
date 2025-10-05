
-- Bảng Thể loại sách
CREATE TABLE TheLoai (
    MaTheLoai INT PRIMARY KEY IDENTITY(1,1),
    TenTheLoai NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500)
);

-- Bảng Tác giả
CREATE TABLE TacGia (
    MaTacGia INT PRIMARY KEY IDENTITY(1,1),
    TenTacGia NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    QuocTich NVARCHAR(50),
    TieuSu NVARCHAR(1000)
);

-- Bảng Nhà xuất bản
CREATE TABLE NhaXuatBan (
    MaNXB INT PRIMARY KEY IDENTITY(1,1),
    TenNXB NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SoDienThoai NVARCHAR(15)
);

-- Bảng Sách
CREATE TABLE Sach (
    MaSach INT PRIMARY KEY IDENTITY(1,1),
    TenSach NVARCHAR(200) NOT NULL,
    MaTacGia INT,
    MaTheLoai INT,
    MaNXB INT,
    NamXuatBan INT,
    SoTrang INT,
    Gia DECIMAL(10,2),
    SoLuong INT DEFAULT 0,
    MoTa NVARCHAR(1000),
    HinhAnh NVARCHAR(200),
    NgayThem DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1,
    FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    FOREIGN KEY (MaTheLoai) REFERENCES TheLoai(MaTheLoai),
    FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
);

-- Bảng Độc giả
CREATE TABLE DocGia (
    MaDocGia INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(200),
    SoDienThoai NVARCHAR(15),
    Email NVARCHAR(100),
    NgayDangKy DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1,
	MatKhau  NVARCHAR(128),
	LanCuoiDangNhap Datetime
);

-- Bảng Quản Thủ Thư
CREATE TABLE ThuThu (
    MaThuThu INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    MatKhau NVARCHAR(128) NOT NULL, -- Mật khẩu đã băm
    VaiTro NVARCHAR(20) DEFAULT N'Thủ Thư', -- Hoặc 'Admin'
    TrangThai BIT DEFAULT 1
);

-- Bảng Phiếu mượn
CREATE TABLE PhieuMuon (
    MaPhieuMuon INT PRIMARY KEY IDENTITY(1,1),
    MaDocGia INT,
    NgayMuon DATETIME DEFAULT GETDATE(),
    NgayHenTra DATETIME,
    NgayTraThucTe DATETIME,
    TrangThai NVARCHAR(20) DEFAULT N'Đang mượn',
    GhiChu NVARCHAR(500),
	MaThuThu INT,
    FOREIGN KEY (MaDocGia) REFERENCES DocGia(MaDocGia),
	FOREIGN KEY ([MaThuThu]) REFERENCES [dbo].[ThuThu] ([MaThuThu])
);

-- Bảng Chi tiết phiếu mượn
CREATE TABLE ChiTietPhieuMuon (
    MaChiTiet INT PRIMARY KEY IDENTITY(1,1),
    MaPhieuMuon INT,
    MaSach INT,
    SoLuongMuon INT DEFAULT 1,
    TrangThai NVARCHAR(20) DEFAULT N'Đang mượn',
    FOREIGN KEY (MaPhieuMuon) REFERENCES PhieuMuon(MaPhieuMuon),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

-- Insert dữ liệu mẫu
INSERT INTO TheLoai (TenTheLoai, MoTa) VALUES 
(N'Văn học', N'Sách văn học trong và ngoài nước'),
(N'Khoa học', N'Sách khoa học và công nghệ'),
(N'Giáo dục', N'Sách giáo khoa và tham khảo'),
(N'Kinh tế', N'Sách về kinh tế và quản trị'),
(N'Lịch sử', N'Sách lịch sử và địa lý');

INSERT INTO TacGia (TenTacGia, QuocTich, TieuSu) VALUES 
(N'Nguyễn Du', N'Việt Nam', N'Đại thi hào Việt Nam'),
(N'Nam Cao', N'Việt Nam', N'Nhà văn hiện thực Việt Nam'),
(N'Vũ Trọng Phụng', N'Việt Nam', N'Nhà văn hiện thực Việt Nam'),
(N'Tô Hoài', N'Việt Nam', N'Nhà văn thiếu nhi Việt Nam');

INSERT INTO NhaXuatBan (TenNXB, DiaChi, SoDienThoai) VALUES 
(N'NXB Giáo dục', N'Hà Nội', '0243456789'),
(N'NXB Kim Đồng', N'Hà Nội', '0243456788'),
(N'NXB Văn học', N'Hà Nội', '0243456787');

INSERT INTO Sach (TenSach, MaTacGia, MaTheLoai, MaNXB, NamXuatBan, SoTrang, Gia, SoLuong, MoTa, HinhAnh) VALUES 
(N'Truyện Kiều', 1, 1, 3, 2020, 200, 50000, 10, N'Tác phẩm bất hủ của Nguyễn Du', 'truyen_kieu.jpg'),
(N'Chí Phèo', 2, 1, 3, 2019, 150, 35000, 8, N'Truyện ngắn nổi tiếng của Nam Cao', 'chi_pheo.jpg'),
(N'Số đỏ', 3, 1, 3, 2018, 300, 65000, 5, N'Tiểu thuyết của Vũ Trọng Phụng', 'so_do.jpg'),
(N'Dế Mèn phiêu lưu ký', 4, 1, 2, 2021, 180, 40000, 12, N'Truyện thiếu nhi của Tô Hoài', 'de_men.jpg');

-- Thêm cột MatKhau và LanDangNhapCuoi vào bảng DocGia
ALTER TABLE DocGia 
ADD MatKhau NVARCHAR(255),
    LanDangNhapCuoi DATETIME;