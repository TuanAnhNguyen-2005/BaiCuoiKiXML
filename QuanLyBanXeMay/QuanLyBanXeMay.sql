USE master;
GO

-- Tạo mới CSDL nếu chưa có và luôn chuyển context sang QuanLyBanXeMay
IF DB_ID('QuanLyBanXeMay') IS NULL
BEGIN
    CREATE DATABASE QuanLyBanXeMay;
    PRINT N'Đã tạo CSDL QuanLyBanXeMay thành công';
END
ELSE
BEGIN
    PRINT N'Đã tìm thấy CSDL QuanLyBanXeMay, sử dụng lại CSDL hiện có';
END
GO

USE QuanLyBanXeMay;
GO

---------------------------------------------------------
-- DỌN SẠCH CẤU TRÚC CŨ (NẾU CÓ)
---------------------------------------------------------
IF OBJECT_ID('AddChiTietHoaDon', 'P') IS NOT NULL
    DROP PROCEDURE AddChiTietHoaDon;
GO

IF OBJECT_ID('CreateHoaDon', 'P') IS NOT NULL
    DROP PROCEDURE CreateHoaDon;
GO

IF OBJECT_ID('ThanhToanHoaDon', 'P') IS NOT NULL
    DROP PROCEDURE ThanhToanHoaDon;
GO

IF OBJECT_ID('sp_DangNhap', 'P') IS NOT NULL
    DROP PROCEDURE sp_DangNhap;
GO

IF OBJECT_ID('DeleteChiTietHoaDon', 'P') IS NOT NULL
    DROP PROCEDURE DeleteChiTietHoaDon;
GO

-- Xóa các view trước
IF OBJECT_ID('vw_NhanVienVaiTro', 'V') IS NOT NULL
    DROP VIEW vw_NhanVienVaiTro;
GO

IF OBJECT_ID('vw_HoaDonChiTiet', 'V') IS NOT NULL
    DROP VIEW vw_HoaDonChiTiet;
GO

-- Xóa các bảng theo thứ tự phụ thuộc
IF OBJECT_ID('ChiTietHoaDon', 'U') IS NOT NULL DROP TABLE ChiTietHoaDon;
IF OBJECT_ID('HoaDon', 'U') IS NOT NULL DROP TABLE HoaDon;
IF OBJECT_ID('LichLamViec', 'U') IS NOT NULL DROP TABLE LichLamViec;
IF OBJECT_ID('KhachHang', 'U') IS NOT NULL DROP TABLE KhachHang;
IF OBJECT_ID('XeMay', 'U') IS NOT NULL DROP TABLE XeMay;
IF OBJECT_ID('DanhMucXe', 'U') IS NOT NULL DROP TABLE DanhMucXe;
IF OBJECT_ID('NhanVien', 'U') IS NOT NULL DROP TABLE NhanVien;
IF OBJECT_ID('TaiKhoan', 'U') IS NOT NULL DROP TABLE TaiKhoan;
IF OBJECT_ID('VaiTro', 'U') IS NOT NULL DROP TABLE VaiTro;
GO


---------------------------------------------------------
-- BẢNG VAI TRÒ
---------------------------------------------------------
CREATE TABLE VaiTro (
    MaVaiTro NVARCHAR(50) PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL
);
GO


---------------------------------------------------------
-- BẢNG TÀI KHOẢN
---------------------------------------------------------
CREATE TABLE TaiKhoan (
    MaTaiKhoan NVARCHAR(50) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    MaVaiTro NVARCHAR(50) NOT NULL,
    FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro)
);
GO


---------------------------------------------------------
-- BẢNG NHÂN VIÊN
---------------------------------------------------------
CREATE TABLE NhanVien (
    MaNhanVien NVARCHAR(50) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgayVaoLam DATE NOT NULL,
    SoDienThoai NVARCHAR(15),
    MaTaiKhoan NVARCHAR(50) UNIQUE,
    FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan)
);
GO


---------------------------------------------------------
-- BẢNG DANH MỤC XE
---------------------------------------------------------
CREATE TABLE DanhMucXe (
    MaDanhMuc NVARCHAR(50) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL
);
GO


---------------------------------------------------------
-- BẢNG XE MÁY
---------------------------------------------------------
CREATE TABLE XeMay (
    MaXe NVARCHAR(50) PRIMARY KEY,
    TenXe NVARCHAR(100) NOT NULL,
    Gia DECIMAL(18,2) NOT NULL CHECK (Gia > 0),
    SoLuong INT NOT NULL CHECK (SoLuong >= 0),
    HinhAnh NVARCHAR(255),
    MauSac NVARCHAR(50),
    MaDanhMuc NVARCHAR(50) NOT NULL,
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMucXe(MaDanhMuc)
);
GO


---------------------------------------------------------
-- BẢNG KHÁCH HÀNG
---------------------------------------------------------
CREATE TABLE KhachHang (
    MaKhachHang NVARCHAR(50) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15),
    DiaChi NVARCHAR(255)
);
GO


---------------------------------------------------------
-- BẢNG HÓA ĐƠN
---------------------------------------------------------
CREATE TABLE HoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    NgayTaoHoaDon DATETIME DEFAULT GETDATE(),
    NgayXuatHoaDon DATETIME,
    PhuongThucThanhToan NVARCHAR(50),
    TrangThai NVARCHAR(50) DEFAULT N'Chưa thanh toán' CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán', N'Đã hủy')),
    MaNhanVien NVARCHAR(50) NOT NULL,
    MaKhachHang NVARCHAR(50) NOT NULL,
    TongTien DECIMAL(18,2) DEFAULT 0 CHECK (TongTien >= 0),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
);
GO


---------------------------------------------------------
-- BẢNG CHI TIẾT HÓA ĐƠN
---------------------------------------------------------
CREATE TABLE ChiTietHoaDon (
    MaHoaDon INT,
    MaXe NVARCHAR(50),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaHoaDon, MaXe),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    FOREIGN KEY (MaXe) REFERENCES XeMay(MaXe)
);
GO


---------------------------------------------------------
-- BẢNG LỊCH LÀM VIỆC
---------------------------------------------------------
CREATE TABLE LichLamViec (
    MaNhanVien NVARCHAR(50),
    NgayLamViec DATE NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    PRIMARY KEY (MaNhanVien, NgayLamViec),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CHECK (GioKetThuc > GioBatDau)
);
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: VAI TRÒ
---------------------------------------------------------
INSERT INTO VaiTro VALUES
('VT001', N'Chủ cửa hàng'),
('VT002', N'Quản lý'),
('VT003', N'Nhân viên bán hàng');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: TÀI KHOẢN
---------------------------------------------------------
-- Xóa nếu tồn tại và chèn mới
DELETE FROM TaiKhoan WHERE MaTaiKhoan IN ('TK001', 'TK002', 'TK003');

INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, MaVaiTro) VALUES 
('TK001', N'chucuahang', '123456', 'VT001'),
('TK002', N'quanly', 'ql123', 'VT002'),
('TK003', N'nhanvien', 'nv123', 'VT003');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: NHÂN VIÊN
---------------------------------------------------------
DELETE FROM NhanVien WHERE MaNhanVien IN ('NV001', 'NV002', 'NV003');

INSERT INTO NhanVien VALUES
('NV001', N'Nguyễn Văn A', '2022-01-01', '0909123456', 'TK001'),
('NV002', N'Trần Thị B', '2022-06-10', '0912345678', 'TK002'),
('NV003', N'Lê Văn C', '2023-03-15', '0932123123', 'TK003');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: DANH MỤC XE
---------------------------------------------------------
DELETE FROM DanhMucXe WHERE MaDanhMuc IN ('DM001', 'DM002', 'DM003', 'DM004');

INSERT INTO DanhMucXe VALUES
('DM001', N'Xe tay ga'),
('DM002', N'Xe số'),
('DM003', N'Xe côn tay'),
('DM004', N'Xe phân khối lớn');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: XE MÁY
---------------------------------------------------------
DELETE FROM XeMay WHERE MaXe IN ('XM001', 'XM002', 'XM003', 'XM004');

INSERT INTO XeMay VALUES
('XM001', N'Honda Vision', 36000000, 20, 'vision.jpg', N'Đỏ', 'DM001'),
('XM002', N'Yamaha Sirius', 21000000, 15, 'sirius.jpg', N'Đen', 'DM002'),
('XM003', N'Honda Winner X', 46000000, 10, 'winnerx.jpg', N'Xanh', 'DM003'),
('XM004', N'Yamaha R3', 129000000, 5, 'r3.jpg', N'Xanh dương', 'DM004');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: KHÁCH HÀNG
---------------------------------------------------------
DELETE FROM KhachHang WHERE MaKhachHang IN ('KH000', 'KH001', 'KH002');

-- Thêm khách hàng mặc định
INSERT INTO KhachHang VALUES
('KH000', N'Khách hàng mặc định', NULL, NULL);

INSERT INTO KhachHang VALUES
('KH001', N'Ngô Minh Huy', '0988888888', N'Hồ Chí Minh'),
('KH002', N'Phạm Thị Hoa', '0977777777', N'Bình Dương');
GO


---------------------------------------------------------
-- DỮ LIỆU MẪU: LỊCH LÀM VIỆC
---------------------------------------------------------
DELETE FROM LichLamViec WHERE MaNhanVien IN ('NV001', 'NV002', 'NV003');

INSERT INTO LichLamViec VALUES
('NV001', '2024-12-01', '08:00', '16:00'),
('NV002', '2024-12-01', '09:00', '17:00'),
('NV003', '2024-12-01', '10:00', '18:00');
GO


---------------------------------------------------------
-- STORED PROCEDURE: THÊM CHI TIẾT HÓA ĐƠN
---------------------------------------------------------
CREATE PROCEDURE AddChiTietHoaDon
    @MaHoaDon INT,
    @MaXe NVARCHAR(50),
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra hóa đơn tồn tại và chưa thanh toán
    IF NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = @MaHoaDon)
    BEGIN
        RAISERROR(N'Mã hóa đơn không tồn tại', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra hóa đơn chưa thanh toán
    IF EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = @MaHoaDon AND TrangThai = N'Đã thanh toán')
    BEGIN
        RAISERROR(N'Không thể thêm sản phẩm vào hóa đơn đã thanh toán', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra xe tồn tại
    IF NOT EXISTS (SELECT 1 FROM XeMay WHERE MaXe = @MaXe)
    BEGIN
        RAISERROR(N'Mã xe không tồn tại', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra số lượng xe còn đủ
    DECLARE @SoLuongTon INT;
    SELECT @SoLuongTon = SoLuong FROM XeMay WHERE MaXe = @MaXe;
    
    IF @SoLuongTon < @SoLuong
    BEGIN
        RAISERROR(N'Số lượng xe không đủ', 16, 1);
        RETURN;
    END
    
    -- Lấy đơn giá từ bảng XeMay
    DECLARE @DonGia DECIMAL(18,2);
    SELECT @DonGia = Gia FROM XeMay WHERE MaXe = @MaXe;
    
    DECLARE @ThanhTien DECIMAL(18,2);
    SET @ThanhTien = @DonGia * @SoLuong;
    
    -- Kiểm tra xem chi tiết hóa đơn đã tồn tại chưa
    IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe)
    BEGIN
        -- Nếu đã tồn tại, cập nhật số lượng và thành tiền
        DECLARE @SoLuongCu INT;
        DECLARE @ThanhTienCu DECIMAL(18,2);
        SELECT @SoLuongCu = SoLuong, @ThanhTienCu = ThanhTien 
        FROM ChiTietHoaDon 
        WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe;
        
        -- Cập nhật số lượng mới
        UPDATE ChiTietHoaDon
        SET SoLuong = SoLuong + @SoLuong,
            ThanhTien = (SoLuong + @SoLuong) * @DonGia
        WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe;
        
        -- Cập nhật tổng tiền hóa đơn (trừ tiền cũ, cộng tiền mới)
        UPDATE HoaDon 
        SET TongTien = TongTien - @ThanhTienCu + ((@SoLuongCu + @SoLuong) * @DonGia)
        WHERE MaHoaDon = @MaHoaDon;
    END
    ELSE
    BEGIN
        -- Nếu chưa tồn tại, thêm mới
        INSERT INTO ChiTietHoaDon (MaHoaDon, MaXe, SoLuong, DonGia, ThanhTien)
        VALUES (@MaHoaDon, @MaXe, @SoLuong, @DonGia, @ThanhTien);
        
        -- Cập nhật tổng tiền hóa đơn
        UPDATE HoaDon 
        SET TongTien = TongTien + @ThanhTien
        WHERE MaHoaDon = @MaHoaDon;
    END
    
    -- Cập nhật số lượng xe
    UPDATE XeMay 
    SET SoLuong = SoLuong - @SoLuong 
    WHERE MaXe = @MaXe;
    
    PRINT N'Đã thêm chi tiết hóa đơn thành công';
END;
GO


---------------------------------------------------------
-- STORED PROCEDURE: TẠO HÓA ĐƠN MỚI
---------------------------------------------------------
CREATE PROCEDURE CreateHoaDon
    @MaKhachHang NVARCHAR(50),
    @MaNhanVien NVARCHAR(50),
    @PhuongThucThanhToan NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @NewMaHoaDon INT;
    
    -- Tạo hóa đơn mới
    INSERT INTO HoaDon (MaKhachHang, MaNhanVien, PhuongThucThanhToan, NgayTaoHoaDon)
    VALUES (@MaKhachHang, @MaNhanVien, @PhuongThucThanhToan, GETDATE());
    
    SET @NewMaHoaDon = SCOPE_IDENTITY();
    
    -- Trả về mã hóa đơn vừa tạo
    SELECT @NewMaHoaDon AS MaHoaDonMoi;
    
    PRINT N'Đã tạo hóa đơn mới với mã: ' + CAST(@NewMaHoaDon AS NVARCHAR(10));
END;
GO


---------------------------------------------------------
-- STORED PROCEDURE: THANH TOÁN HÓA ĐƠN
---------------------------------------------------------
CREATE PROCEDURE ThanhToanHoaDon
    @MaHoaDon INT,
    @PhuongThucThanhToan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra hóa đơn tồn tại
    IF NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = @MaHoaDon)
    BEGIN
        RAISERROR(N'Mã hóa đơn không tồn tại', 16, 1);
        RETURN;
    END
    
    -- Cập nhật thông tin thanh toán
    UPDATE HoaDon 
    SET PhuongThucThanhToan = @PhuongThucThanhToan,
        NgayXuatHoaDon = GETDATE(),
        TrangThai = N'Đã thanh toán'
    WHERE MaHoaDon = @MaHoaDon;
    
    PRINT N'Đã thanh toán hóa đơn ' + CAST(@MaHoaDon AS NVARCHAR(10));
END;
GO


---------------------------------------------------------
-- STORED PROCEDURE: ĐĂNG NHẬP
---------------------------------------------------------
CREATE PROCEDURE sp_DangNhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tk.MaTaiKhoan,
        tk.TenDangNhap,
        tk.MaVaiTro,
        vt.TenVaiTro,
        nv.MaNhanVien,
        nv.HoTen,
        nv.SoDienThoai
    FROM TaiKhoan tk
    INNER JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
    LEFT JOIN NhanVien nv ON tk.MaTaiKhoan = nv.MaTaiKhoan
    WHERE tk.TenDangNhap = @TenDangNhap 
    AND tk.MatKhau = @MatKhau;
END;
GO


---------------------------------------------------------
-- STORED PROCEDURE: XÓA CHI TIẾT HÓA ĐƠN
---------------------------------------------------------
CREATE PROCEDURE DeleteChiTietHoaDon
    @MaHoaDon INT,
    @MaXe NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra hóa đơn tồn tại và chưa thanh toán
    IF NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = @MaHoaDon)
    BEGIN
        RAISERROR(N'Mã hóa đơn không tồn tại', 16, 1);
        RETURN;
    END
    
    IF EXISTS (SELECT 1 FROM HoaDon WHERE MaHoaDon = @MaHoaDon AND TrangThai = N'Đã thanh toán')
    BEGIN
        RAISERROR(N'Không thể xóa sản phẩm khỏi hóa đơn đã thanh toán', 16, 1);
        RETURN;
    END
    
    -- Kiểm tra chi tiết hóa đơn tồn tại
    IF NOT EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe)
    BEGIN
        RAISERROR(N'Chi tiết hóa đơn không tồn tại', 16, 1);
        RETURN;
    END
    
    -- Lấy thông tin để hoàn trả số lượng và cập nhật tổng tiền
    DECLARE @SoLuong INT;
    DECLARE @ThanhTien DECIMAL(18,2);
    SELECT @SoLuong = SoLuong, @ThanhTien = ThanhTien 
    FROM ChiTietHoaDon 
    WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe;
    
    -- Xóa chi tiết hóa đơn
    DELETE FROM ChiTietHoaDon 
    WHERE MaHoaDon = @MaHoaDon AND MaXe = @MaXe;
    
    -- Hoàn trả số lượng xe
    UPDATE XeMay 
    SET SoLuong = SoLuong + @SoLuong 
    WHERE MaXe = @MaXe;
    
    -- Cập nhật tổng tiền hóa đơn
    UPDATE HoaDon 
    SET TongTien = TongTien - @ThanhTien
    WHERE MaHoaDon = @MaHoaDon;
    
    PRINT N'Đã xóa chi tiết hóa đơn thành công';
END;
GO


---------------------------------------------------------
-- VIEW: XEM THÔNG TIN HÓA ĐƠN CHI TIẾT
---------------------------------------------------------
CREATE VIEW vw_HoaDonChiTiet AS
SELECT 
    hd.MaHoaDon,
    hd.NgayTaoHoaDon,
    hd.NgayXuatHoaDon,
    hd.PhuongThucThanhToan,
    hd.TrangThai,
    hd.TongTien,
    kh.MaKhachHang,
    kh.HoTen AS TenKhachHang,
    kh.SoDienThoai AS SDTKhachHang,
    nv.MaNhanVien,
    nv.HoTen AS TenNhanVien,
    cthd.MaXe,
    xm.TenXe,
    cthd.SoLuong,
    cthd.DonGia,
    cthd.ThanhTien
FROM HoaDon hd
LEFT JOIN KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
LEFT JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
LEFT JOIN ChiTietHoaDon cthd ON hd.MaHoaDon = cthd.MaHoaDon
LEFT JOIN XeMay xm ON cthd.MaXe = xm.MaXe;
GO


---------------------------------------------------------
-- VIEW: XEM NHÂN VIÊN VÀ VAI TRÒ
---------------------------------------------------------
CREATE VIEW vw_NhanVienVaiTro AS
SELECT 
    nv.MaNhanVien,
    nv.HoTen,
    nv.NgayVaoLam,
    nv.SoDienThoai,
    tk.TenDangNhap,
    vt.MaVaiTro,
    vt.TenVaiTro
FROM NhanVien nv
INNER JOIN TaiKhoan tk ON nv.MaTaiKhoan = tk.MaTaiKhoan
INNER JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro;
GO


---------------------------------------------------------
-- TẠO INDEXES ĐỂ TĂNG HIỆU SUẤT TRUY VẤN
---------------------------------------------------------
-- Index cho bảng HoaDon
CREATE NONCLUSTERED INDEX IX_HoaDon_NgayTaoHoaDon ON HoaDon(NgayTaoHoaDon);
CREATE NONCLUSTERED INDEX IX_HoaDon_MaNhanVien ON HoaDon(MaNhanVien);
CREATE NONCLUSTERED INDEX IX_HoaDon_MaKhachHang ON HoaDon(MaKhachHang);
CREATE NONCLUSTERED INDEX IX_HoaDon_TrangThai ON HoaDon(TrangThai);
GO

-- Index cho bảng ChiTietHoaDon
CREATE NONCLUSTERED INDEX IX_ChiTietHoaDon_MaHoaDon ON ChiTietHoaDon(MaHoaDon);
CREATE NONCLUSTERED INDEX IX_ChiTietHoaDon_MaXe ON ChiTietHoaDon(MaXe);
GO

-- Index cho bảng XeMay
CREATE NONCLUSTERED INDEX IX_XeMay_MaDanhMuc ON XeMay(MaDanhMuc);
GO

-- Index cho bảng LichLamViec
CREATE NONCLUSTERED INDEX IX_LichLamViec_NgayLamViec ON LichLamViec(NgayLamViec);
GO


---------------------------------------------------------
-- CHÈN DỮ LIỆU HÓA ĐƠN MẪU
---------------------------------------------------------
PRINT N'Tạo dữ liệu hóa đơn mẫu...';

-- Hóa đơn 1
EXEC CreateHoaDon 'KH001', 'NV003', N'Tiền mặt';
EXEC AddChiTietHoaDon 1, 'XM001', 1;
EXEC ThanhToanHoaDon 1, N'Tiền mặt';

-- Hóa đơn 2
EXEC CreateHoaDon 'KH002', 'NV003', N'Chuyển khoản';
EXEC AddChiTietHoaDon 2, 'XM002', 1;
EXEC AddChiTietHoaDon 2, 'XM003', 1;
EXEC ThanhToanHoaDon 2, N'Chuyển khoản';

-- Hóa đơn 3 (chưa thanh toán)
EXEC CreateHoaDon 'KH001', 'NV003', NULL;
EXEC AddChiTietHoaDon 3, 'XM004', 1;
GO


---------------------------------------------------------
-- KIỂM TRA DỮ LIỆU
---------------------------------------------------------
PRINT N'=============================================';
PRINT N'KIỂM TRA DỮ LIỆU ĐÃ TẠO';
PRINT N'=============================================';

PRINT N'--- DANH SÁCH NHÂN VIÊN VÀ VAI TRÒ ---';
SELECT * FROM vw_NhanVienVaiTro;
GO

PRINT N'--- THÔNG TIN HÓA ĐƠN ---';
SELECT * FROM vw_HoaDonChiTiet;
GO

PRINT N'--- THÔNG TIN CƠ SỞ DỮ LIỆU ---';
DECLARE @SoVaiTro INT, @SoTaiKhoan INT, @SoNhanVien INT, @SoXe INT, @SoHoaDon INT;
SELECT @SoVaiTro = COUNT(*) FROM VaiTro;
SELECT @SoTaiKhoan = COUNT(*) FROM TaiKhoan;
SELECT @SoNhanVien = COUNT(*) FROM NhanVien;
SELECT @SoXe = COUNT(*) FROM XeMay;
SELECT @SoHoaDon = COUNT(*) FROM HoaDon;

PRINT N'Tổng số vai trò: ' + CAST(@SoVaiTro AS NVARCHAR(10));
PRINT N'Tổng số tài khoản: ' + CAST(@SoTaiKhoan AS NVARCHAR(10));
PRINT N'Tổng số nhân viên: ' + CAST(@SoNhanVien AS NVARCHAR(10));
PRINT N'Tổng số xe: ' + CAST(@SoXe AS NVARCHAR(10));
PRINT N'Tổng số hóa đơn: ' + CAST(@SoHoaDon AS NVARCHAR(10));
PRINT N'=============================================';
PRINT N'HOÀN THÀNH CẬP NHẬT DATABASE QUẢN LÝ BÁN XE MÁY!';
PRINT N'=============================================';
GO