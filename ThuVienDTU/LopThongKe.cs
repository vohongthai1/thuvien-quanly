using System;
using System.Data;
using System.Data.SqlClient;

namespace ThuVienDTU
{
    public class LopThongKe
    {
        private LopKetNoi kn = new LopKetNoi();

        /// <summary>
        /// Thống kê số lượng sách mượn theo ngày
        /// </summary>
        public DataTable ThongKeMuonSachTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT 
                    CONVERT(DATE, NgayMuon) AS Ngay,
                    COUNT(*) AS SoLuong,
                    'Mượn sách' AS LoaiGiaoDich
                FROM PhieuMuon
                WHERE NgayMuon BETWEEN @TuNgay AND @DenNgay
                GROUP BY CONVERT(DATE, NgayMuon)
                ORDER BY Ngay DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Thống kê số lượng sách trả theo ngày
        /// </summary>
        public DataTable ThongKeTraSachTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT 
                    CONVERT(DATE, NgayTraThucTe) AS Ngay,
                    COUNT(*) AS SoLuong,
                    'Trả sách' AS LoaiGiaoDich
                FROM PhieuMuon
                WHERE NgayTraThucTe IS NOT NULL 
                    AND NgayTraThucTe BETWEEN @TuNgay AND @DenNgay
                GROUP BY CONVERT(DATE, NgayTraThucTe)
                ORDER BY Ngay DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Thống kê tổng hợp mượn và trả sách theo tháng
        /// </summary>
        public DataTable ThongKeMuonTraTheoThang(int nam)
        {
            string sql = @"
                SELECT 
                    MONTH(NgayMuon) AS Thang,
                    COUNT(*) AS SoLuongMuon,
                    (SELECT COUNT(*) 
                     FROM PhieuMuon 
                     WHERE YEAR(NgayTraThucTe) = @Nam 
                        AND MONTH(NgayTraThucTe) = MONTH(pm.NgayMuon)) AS SoLuongTra
                FROM PhieuMuon pm
                WHERE YEAR(NgayMuon) = @Nam
                GROUP BY MONTH(NgayMuon)
                ORDER BY Thang";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Nam", nam)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Thống kê sách được mượn nhiều nhất
        /// </summary>
        public DataTable ThongKeSachMuonNhieuNhat(int top = 10)
        {
            string sql = @"
                SELECT TOP " + top + @"
                    s.MaSach,
                    s.TenSach,
                    tg.TenTacGia,
                    COUNT(ct.MaSach) AS SoLanMuon
                FROM Sach s
                INNER JOIN ChiTietPhieuMuon ct ON s.MaSach = ct.MaSach
                INNER JOIN TacGia tg ON s.MaTacGia = tg.MaTacGia
                GROUP BY s.MaSach, s.TenSach, tg.TenTacGia
                ORDER BY SoLanMuon DESC";

            return kn.LoadData(sql);
        }

        /// <summary>
        /// Thống kê độc giả mượn nhiều nhất
        /// </summary>
        public DataTable ThongKeDocGiaMuonNhieuNhat(int top = 10)
        {
            string sql = @"
                SELECT TOP " + top + @"
                    dg.MaDocGia,
                    dg.HoTen,
                    dg.SoDienThoai,
                    COUNT(pm.MaPhieuMuon) AS SoLanMuon
                FROM DocGia dg
                INNER JOIN PhieuMuon pm ON dg.MaDocGia = pm.MaDocGia
                GROUP BY dg.MaDocGia, dg.HoTen, dg.SoDienThoai
                ORDER BY SoLanMuon DESC";

            return kn.LoadData(sql);
        }

        /// <summary>
        /// Thống kê sách quá hạn chưa trả
        /// </summary>
        public DataTable ThongKeSachQuaHan()
        {
            string sql = @"
                SELECT 
                    pm.MaPhieuMuon,
                    dg.HoTen AS TenDocGia,
                    s.TenSach,
                    pm.NgayMuon,
                    pm.NgayHenTra,
                    DATEDIFF(DAY, pm.NgayHenTra, GETDATE()) AS SoNgayQuaHan
                FROM PhieuMuon pm
                INNER JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia
                INNER JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                INNER JOIN Sach s ON ct.MaSach = s.MaSach
                WHERE pm.NgayTraThucTe IS NULL 
                    AND pm.NgayHenTra < GETDATE()
                    AND pm.TrangThai = N'Đang mượn'
                ORDER BY SoNgayQuaHan DESC";

            return kn.LoadData(sql);
        }

        /// <summary>
        /// Thống kê tổng quan thư viện
        /// </summary>
        public DataTable ThongKeTongQuan()
        {
            string sql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Sach WHERE TrangThai = 1) AS TongSach,
                    (SELECT SUM(SoLuong) FROM Sach WHERE TrangThai = 1) AS TongSoLuongSach,
                    (SELECT COUNT(*) FROM DocGia WHERE TrangThai = 1) AS TongDocGia,
                    (SELECT COUNT(*) FROM PhieuMuon WHERE TrangThai = N'Đang mượn') AS SachDangMuon,
                    (SELECT COUNT(*) FROM PhieuMuon WHERE NgayTraThucTe IS NULL AND NgayHenTra < GETDATE()) AS SachQuaHan";

            return kn.LoadData(sql);
        }

        /// <summary>
        /// Thống kê theo thể loại sách
        /// </summary>
        public DataTable ThongKeSachTheoTheLoai()
        {
            string sql = @"
                SELECT 
                    tl.TenTheLoai,
                    COUNT(s.MaSach) AS SoLuongSach,
                    SUM(s.SoLuong) AS TongSoLuong,
                    COUNT(DISTINCT ct.MaPhieuMuon) AS SoLanMuon
                FROM TheLoai tl
                LEFT JOIN Sach s ON tl.MaTheLoai = s.MaTheLoai
                LEFT JOIN ChiTietPhieuMuon ct ON s.MaSach = ct.MaSach
                WHERE s.TrangThai = 1
                GROUP BY tl.TenTheLoai
                ORDER BY SoLuongSach DESC";

            return kn.LoadData(sql);
        }

        /// <summary>
        /// Thống kê doanh thu (nếu có phí mượn)
        /// </summary>
        public DataTable ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT 
                    CONVERT(DATE, pm.NgayMuon) AS Ngay,
                    COUNT(pm.MaPhieuMuon) AS SoPhieuMuon,
                    SUM(ct.SoLuongMuon) AS TongSachMuon
                FROM PhieuMuon pm
                INNER JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                WHERE pm.NgayMuon BETWEEN @TuNgay AND @DenNgay
                GROUP BY CONVERT(DATE, pm.NgayMuon)
                ORDER BY Ngay DESC";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Báo cáo mượn sách theo ngày với bộ lọc
        /// </summary>
        public DataTable BaoCaoMuonSachTheoNgay(DateTime ngay)
        {
            string sql = @"
                SELECT 
                    ROW_NUMBER() OVER (ORDER BY pm.MaPhieuMuon) AS STT,
                    'Mượn sách' AS Loai,
                    COUNT(ct.MaSach) AS SoLuong,
                    FORMAT(pm.NgayMuon, 'dd/MM/yyyy') AS ThoiGian
                FROM PhieuMuon pm
                INNER JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                WHERE CONVERT(DATE, pm.NgayMuon) = @Ngay
                GROUP BY pm.MaPhieuMuon, pm.NgayMuon";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Ngay", ngay)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Báo cáo trả sách theo ngày
        /// </summary>
        public DataTable BaoCaoTraSachTheoNgay(DateTime ngay)
        {
            string sql = @"
                SELECT 
                    ROW_NUMBER() OVER (ORDER BY pm.MaPhieuMuon) AS STT,
                    'Trả sách' AS Loai,
                    COUNT(ct.MaSach) AS SoLuong,
                    FORMAT(pm.NgayTraThucTe, 'dd/MM/yyyy') AS ThoiGian
                FROM PhieuMuon pm
                INNER JOIN ChiTietPhieuMuon ct ON pm.MaPhieuMuon = ct.MaPhieuMuon
                WHERE CONVERT(DATE, pm.NgayTraThucTe) = @Ngay
                GROUP BY pm.MaPhieuMuon, pm.NgayTraThucTe";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Ngay", ngay)
            };

            return kn.LoadData(sql, parameters);
        }

        /// <summary>
        /// Báo cáo tùy chọn theo loại và khoảng thời gian
        /// </summary>
        public DataTable BaoCaoTuyChon(string loaiBaoCao, DateTime tuNgay, DateTime denNgay)
        {
            string sql = "";

            switch (loaiBaoCao)
            {
                case "muon_theo_ngay":
                    sql = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY CONVERT(DATE, pm.NgayMuon)) AS STT,
                            'Mượn sách' AS Loai,
                            COUNT(*) AS SoLuong,
                            FORMAT(CONVERT(DATE, pm.NgayMuon), 'MM/yyyy') AS ThoiGian
                        FROM PhieuMuon pm
                        WHERE pm.NgayMuon BETWEEN @TuNgay AND @DenNgay
                        GROUP BY CONVERT(DATE, pm.NgayMuon)";
                    break;

                case "tra_theo_ngay":
                    sql = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY CONVERT(DATE, pm.NgayTraThucTe)) AS STT,
                            'Trả sách' AS Loai,
                            COUNT(*) AS SoLuong,
                            FORMAT(CONVERT(DATE, pm.NgayTraThucTe), 'MM/yyyy') AS ThoiGian
                        FROM PhieuMuon pm
                        WHERE pm.NgayTraThucTe BETWEEN @TuNgay AND @DenNgay
                        GROUP BY CONVERT(DATE, pm.NgayTraThucTe)";
                    break;

                case "sach_qua_han":
                    sql = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY pm.MaPhieuMuon) AS STT,
                            'Sách quá hạn' AS Loai,
                            COUNT(*) AS SoLuong,
                            FORMAT(GETDATE(), 'MM/yyyy') AS ThoiGian
                        FROM PhieuMuon pm
                        WHERE pm.NgayTraThucTe IS NULL 
                            AND pm.NgayHenTra < GETDATE()
                            AND pm.TrangThai = N'Đang mượn'
                        GROUP BY pm.MaPhieuMuon";
                    break;
            }

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };

            return kn.LoadData(sql, parameters);
        }
    }
}