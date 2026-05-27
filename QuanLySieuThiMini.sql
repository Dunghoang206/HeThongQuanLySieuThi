CREATE DATABASE DoAn1_HoangTienDung_QuanLySieuThiMini
GO
USE DoAn1_HoangTienDung_QuanLySieuThiMini
GO

CREATE TABLE NhanVien (
    MaNV NVARCHAR(10) PRIMARY KEY,
    TenNV NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(200),
    SDT NVARCHAR(15),
    Email NVARCHAR(100),
    Luong FLOAT
);

CREATE TABLE KhachHang (
    MaKH NVARCHAR(10) PRIMARY KEY,
    TenKH NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    SDT NVARCHAR(15),
    DiaChi NVARCHAR(200)
);

CREATE TABLE NhaCungCap (
    MaNCC NVARCHAR(10) PRIMARY KEY,
    TenNCC NVARCHAR(100),
    DiaChi NVARCHAR(200),
    SDT NVARCHAR(15),
    Email NVARCHAR(100)
);

CREATE TABLE LoaiSanPham (
    MaLoai NVARCHAR(10) PRIMARY KEY,
    TenLoai NVARCHAR(100)
);

CREATE TABLE KhuyenMai (
    MaKM NVARCHAR(10) PRIMARY KEY,
    TenKM NVARCHAR(100),
    GiamGia FLOAT,
    NgayBatDau DATE,
    NgayKetThuc DATE
);

CREATE TABLE SanPham (
    MaSP NVARCHAR(10) PRIMARY KEY,
    MaNCC NVARCHAR(10),
    MaLoai NVARCHAR(10),
    TenSP NVARCHAR(100),
    GiaNhap FLOAT,
    GiaBan FLOAT,
    SLTon INT,
    NgaySX DATE,
    NgayHH DATE,

    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai)
);
CREATE TABLE HoaDon (
    MaHD NVARCHAR(10) PRIMARY KEY,
    MaNV NVARCHAR(10),
    MaKH NVARCHAR(10),
    NgayLap DATE,
    TongTien FLOAT,
    MaKM NVARCHAR(10),

    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaKM) REFERENCES KhuyenMai(MaKM)
);

CREATE TABLE ChiTietHoaDon (
    MaCTHD NVARCHAR(10) PRIMARY KEY,
    MaHD NVARCHAR(10),
    MaSP NVARCHAR(10),
    SoLuong INT,
    DonGia FLOAT,
    ThanhTien FLOAT,

    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);


CREATE TABLE PhieuNhap (
    MaPN NVARCHAR(10) PRIMARY KEY,
    MaNV NVARCHAR(10) NOT NULL,
    MaNCC NVARCHAR(10) NOT NULL,
    NgayNhap DATE NOT NULL,
    TongTien FLOAT DEFAULT 0,

    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);

CREATE TABLE ChiTietPhieuNhap (
    MaCTPN NVARCHAR(10) PRIMARY KEY,
    MaPN NVARCHAR(10),
    MaSP NVARCHAR(10),
    SoLuong INT,
    GiaNhap FLOAT,
    ThanhTien AS (SoLuong * GiaNhap),

    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,

    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(100),
    MaNV NVARCHAR(10),
    Quyen NVARCHAR(20),

    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

INSERT INTO NhanVien VALUES 
('NV01', N'Nguyễn Văn A', '2000-01-01', N'Nam', N'Hà Nội', '0123456789', 'a@gmail.com', 10000000),
('NV02', N'Trần Thị B', '2001-02-02', N'Nữ', N'Hà Nội', '0987654321', 'b@gmail.com', 7000000);

INSERT INTO TaiKhoan VALUES
('admin', '123', 'NV01', N'Quản Lý'),
('nv01', '123', 'NV02', N'Nhân Viên');

INSERT INTO LoaiSanPham VALUES
('L01', N'Nước uống'), ('L02', N'Bánh kẹo'), ('L03', N'Sữa'),
('L04', N'Gia vị'), ('L05', N'Đồ hộp'), ('L06', N'Đồ đông lạnh'),
('L07', N'Rau củ'), ('L08', N'Trái cây'), ('L09', N'Mì gói'),
('L10', N'Bia rượu'), ('L11', N'Đồ gia dụng'), ('L12', N'Mỹ phẩm'),
('L13', N'Văn phòng phẩm'), ('L14', N'Thực phẩm khô'), ('L15', N'Khác');

INSERT INTO NhaCungCap VALUES
('NCC01', N'ABC', N'HN', '0901', 'a@gmail.com'),
('NCC02', N'XYZ', N'HCM', '0902', 'b@gmail.com'),
('NCC03', N'Vinamilk', N'HN', '0903', 'c@gmail.com'),
('NCC04', N'Pepsi', N'HCM', '0904', 'd@gmail.com'),
('NCC05', N'Coca', N'HN', '0905', 'e@gmail.com'),
('NCC06', N'Orion', N'HN', '0906', 'f@gmail.com'),
('NCC07', N'Acecook', N'HCM', '0907', 'g@gmail.com'),
('NCC08', N'Masan', N'HN', '0908', 'h@gmail.com'),
('NCC09', N'Unilever', N'HCM', '0909', 'i@gmail.com'),
('NCC10', N'P&G', N'HN', '0910', 'j@gmail.com'),
('NCC11', N'KinhDo', N'HCM', '0911', 'k@gmail.com'),
('NCC12', N'HoaPhat', N'HN', '0912', 'l@gmail.com'),
('NCC13', N'Lavie', N'HCM', '0913', 'm@gmail.com'),
('NCC14', N'ThanhLong', N'HN', '0914', 'n@gmail.com'),
('NCC15', N'GreenFarm', N'HCM', '0915', 'o@gmail.com');

INSERT INTO SanPham VALUES
('SP01','NCC01','L01',N'Nước suối',3000,5000,100,'2025-01-01','2026-01-01'),
('SP02','NCC02','L02',N'Bánh Oreo',8000,12000,50,'2025-01-01','2025-12-01'),
('SP03','NCC03','L03',N'Sữa Vinamilk',10000,15000,60,'2025-01-01','2025-12-01'),
('SP04','NCC04','L01',N'Pepsi',7000,10000,70,'2025-01-01','2025-12-01'),
('SP05','NCC05','L01',N'Coca Cola',7000,10000,70,'2025-01-01','2025-12-01'),
('SP06','NCC06','L02',N'Bánh ChocoPie',12000,18000,40,'2025-01-01','2025-12-01'),
('SP07','NCC07','L09',N'Mì Hảo Hảo',3500,5000,200,'2025-01-01','2025-12-01'),
('SP08','NCC08','L04',N'Nước mắm',15000,25000,30,'2025-01-01','2025-12-01'),
('SP09','NCC09','L11',N'Nước rửa chén',20000,30000,25,'2025-01-01','2025-12-01'),
('SP10','NCC10','L11',N'Dầu gội',50000,70000,20,'2025-01-01','2025-12-01'),
('SP11','NCC11','L02',N'Bánh Trung Thu',40000,60000,15,'2025-01-01','2025-12-01'),
('SP12','NCC12','L11',N'Nồi cơm điện',500000,700000,10,'2025-01-01','2025-12-01'),
('SP13','NCC13','L01',N'Nước Lavie',4000,6000,100,'2025-01-01','2025-12-01'),
('SP14','NCC14','L08',N'Thanh long',10000,15000,80,'2025-01-01','2025-12-01'),
('SP15','NCC15','L07',N'Rau sạch',5000,8000,90,'2025-01-01','2025-12-01');

INSERT INTO KhachHang VALUES
('KH01', N'Nguyễn Văn An', N'Nam', '0901000001', N'Hà Nội'),
('KH02', N'Trần Thị Bích', N'Nữ', '0901000002', N'Hà Nội'),
('KH03', N'Lê Văn Cường', N'Nam', '0901000003', N'Hồ Chí Minh'),
('KH04', N'Phạm Thị Dung', N'Nữ', '0901000004', N'Đà Nẵng'),
('KH05', N'Hoàng Văn Em', N'Nam', '0901000005', N'Hải Phòng'),
('KH06', N'Đặng Thị Hoa', N'Nữ', '0901000006', N'Hà Nội'),
('KH07', N'Bùi Văn Giang', N'Nam', '0901000007', N'Hồ Chí Minh'),
('KH08', N'Vũ Thị Hạnh', N'Nữ', '0901000008', N'Hà Nội'),
('KH09', N'Phan Văn Khánh', N'Nam', '0901000009', N'Cần Thơ'),
('KH10', N'Ngô Thị Lan', N'Nữ', '0901000010', N'Hải Dương'),
('KH11', N'Đỗ Văn Minh', N'Nam', '0901000011', N'Hà Nội'),
('KH12', N'Lý Thị Ngọc', N'Nữ', '0901000012', N'Hồ Chí Minh'),
('KH13', N'Trịnh Văn Phúc', N'Nam', '0901000013', N'Quảng Ninh'),
('KH14', N'Hồ Thị Quỳnh', N'Nữ', '0901000014', N'Huế'),
('KH15', N'Nguyễn Văn Sơn', N'Nam', '0901000015', N'Hà Nội');

INSERT INTO KhuyenMai VALUES
('KM01',N'KM1',0.1,'2025-01-01','2025-12-31'),
('KM02',N'KM2',0.2,'2025-01-01','2025-12-31'),
('KM03',N'KM3',0.15,'2025-01-01','2025-12-31'),
('KM04',N'KM4',0.05,'2025-01-01','2025-12-31'),
('KM05',N'KM5',0.1,'2025-01-01','2025-12-31'),
('KM06',N'KM6',0.2,'2025-01-01','2025-12-31'),
('KM07',N'KM7',0.1,'2025-01-01','2025-12-31'),
('KM08',N'KM8',0.05,'2025-01-01','2025-12-31'),
('KM09',N'KM9',0.15,'2025-01-01','2025-12-31'),
('KM10',N'KM10',0.2,'2025-01-01','2025-12-31'),
('KM11',N'KM11',0.1,'2025-01-01','2025-12-31'),
('KM12',N'KM12',0.05,'2025-01-01','2025-12-31'),
('KM13',N'KM13',0.15,'2025-01-01','2025-12-31'),
('KM14',N'KM14',0.2,'2025-01-01','2025-12-31'),
('KM15',N'KM15',0.1,'2025-01-01','2025-12-31');

INSERT INTO HoaDon VALUES
('HD01','NV01','KH01','2025-05-01',0,'KM01'),
('HD02','NV01','KH02','2025-05-02',0,'KM02'),
('HD03','NV02','KH03','2025-05-03',0,'KM03'),
('HD04','NV02','KH04','2025-05-04',0,'KM04'),
('HD05','NV01','KH05','2025-05-05',0,'KM05'),
('HD06','NV02','KH06','2025-05-06',0,'KM06'),
('HD07','NV01','KH07','2025-05-07',0,'KM07'),
('HD08','NV02','KH08','2025-05-08',0,'KM08'),
('HD09','NV01','KH09','2025-05-09',0,'KM09'),
('HD10','NV02','KH10','2025-05-10',0,'KM10'),
('HD11','NV01','KH11','2025-05-11',0,'KM11'),
('HD12','NV02','KH12','2025-05-12',0,'KM12'),
('HD13','NV01','KH13','2025-05-13',0,'KM13'),
('HD14','NV02','KH14','2025-05-14',0,'KM14'),
('HD15','NV01','KH15','2025-05-15',0,'KM15');
select * from ChiTietHoaDon
INSERT INTO ChiTietHoaDon VALUES
('CTHD01','HD01','SP01',2,5000,10000),
('CTHD02','HD01','SP02',1,12000,12000),
('CTHD03','HD01','SP03',2,15000,30000),
('CTHD04','HD02','SP04',3,10000,30000),
('CTHD05','HD02','SP05',2,10000,20000),
('CTHD06','HD03','SP06',1,18000,18000),
('CTHD07','HD03','SP07',5,5000,25000),
('CTHD08','HD04','SP08',1,25000,25000),
('CTHD09','HD04','SP09',1,30000,30000),
('CTHD10','HD05','SP10',1,70000,70000);

INSERT INTO PhieuNhap VALUES
('PN01','NV01','NCC01','2025-01-01',3000,50),
('PN02','NV01','NCC02','2025-01-02',8000,30),
('PN03','NV02','NCC03','2025-01-03',10000,40),
('PN04','NV02','NCC04','2025-01-04',7000,60),
('PN05','NV01','NCC05','2025-01-05',7000,60),

('PN06','NV02','NCC06','2025-01-06',12000,20),
('PN07','NV01','NCC07','2025-01-07',3500,100),
('PN08','NV02','NCC08','2025-01-08',15000,25),
('PN09','NV01','NCC09','2025-01-09',20000,20),
('PN10','NV02','NCC10','2025-01-10',50000,15),

('PN11','NV01','NCC11','2025-01-11',40000,10),
('PN12','NV02','NCC12','2025-01-12',500000,5),
('PN13','NV01','NCC13','2025-01-13',4000,80),
('PN14','NV02','NCC14','2025-01-14',10000,50),
('PN15','NV01','NCC15','2025-01-15',5000,70);

INSERT INTO ChiTietPhieuNhap VALUES
('CTPN01','PN01','SP01',50,3000,150000,N'Nước suối'),
('CTPN02','PN01','SP02',30,8000,240000,N'Bánh Oreo'),
('CTPN03','PN01','SP03',40,10000,400000,N'Sữa Vinamilk'),
('CTPN04','PN01','SP04',60,7000,420000,N'Pepsi'),
('CTPN05','PN01','SP05',60,7000,420000,N'Coca Cola'),
('CTPN06','PN01','SP06',20,12000,240000,N'ChocoPie'),
('CTPN07','PN01','SP07',100,3500,350000,N'Mì Hảo Hảo'),
('CTPN08','PN01','SP08',25,15000,375000,N'Nước mắm'),
('CTPN09','PN01','SP09',20,20000,400000,N'Nước rửa chén'),
('CTPN10','PN01','SP10',15,50000,750000,N'Dầu gội'),
('CTPN11','PN01','SP11',10,40000,400000,N'Bánh Trung Thu'),
('CTPN12','PN01','SP12',5,500000,2500000,N'Nồi cơm điện'),
('CTPN13','PN01','SP13',80,4000,320000,N'Nước Lavie'),
('CTPN14','PN01','SP14',50,10000,500000,N'Thanh long'),
('CTPN15','PN01','SP15',70,5000,350000,N'Rau sạch');
GO

CREATE PROCEDURE sp_DangNhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        tk.TenDangNhap,
        tk.Quyen,
        nv.TenNV
    FROM TaiKhoan tk
    JOIN NhanVien nv ON tk.MaNV = nv.MaNV
    WHERE tk.TenDangNhap = @TenDangNhap
      AND tk.MatKhau = @MatKhau
END
GO

CREATE PROCEDURE sp_LayThongTinTaiKhoan
    @TenDangNhap NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        tk.TenDangNhap,
        tk.Quyen,
        nv.TenNV
    FROM TaiKhoan tk
    INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV
    WHERE tk.TenDangNhap = @TenDangNhap
END
GO

-- === Nhân Viên === --
CREATE PROCEDURE sp_LayNhanVien
AS
BEGIN
    SELECT * FROM NhanVien
END
GO
--
CREATE PROCEDURE sp_ThemNhanVien
@MaNV NVARCHAR(10),
@TenNV NVARCHAR(100),
@NgaySinh DATE,
@GioiTinh NVARCHAR(10),
@DiaChi NVARCHAR(200),
@SDT NVARCHAR(15),
@Email NVARCHAR(100),
@Luong FLOAT
AS
BEGIN
    INSERT INTO NhanVien
    VALUES (@MaNV,@TenNV,@NgaySinh,@GioiTinh,@DiaChi,@SDT,@Email,@Luong)
END
GO
--
CREATE PROCEDURE sp_SuaNhanVien
@MaNV NVARCHAR(10),
@TenNV NVARCHAR(100),
@NgaySinh DATE,
@GioiTinh NVARCHAR(10),
@DiaChi NVARCHAR(200),
@SDT NVARCHAR(15),
@Email NVARCHAR(100),
@Luong FLOAT
AS
BEGIN
    IF NOT EXISTS (
        SELECT *
        FROM NhanVien
        WHERE MaNV = @MaNV
    )
    BEGIN
        RAISERROR (N'Không tìm thấy nhân viên',16,1)
        RETURN
    END

    UPDATE NhanVien
    SET
        TenNV = @TenNV,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        DiaChi = @DiaChi,
        SDT = @SDT,
        Email = @Email,
        Luong = @Luong
    WHERE MaNV = @MaNV
END
GO
--
CREATE PROCEDURE sp_XoaNhanVien
@MaNV NVARCHAR(10)
AS
BEGIN
    IF NOT EXISTS (
        SELECT *
        FROM NhanVien
        WHERE MaNV = @MaNV
    )
    BEGIN
        RAISERROR (N'Không tìm thấy nhân viên',16,1)
        RETURN
    END

    IF EXISTS (
        SELECT *
        FROM HoaDon
        WHERE MaNV = @MaNV
    )
    BEGIN
        RAISERROR (N'Nhân viên đã tồn tại trong hóa đơn',16,1)
        RETURN
    END

    IF EXISTS (
        SELECT *
        FROM PhieuNhap
        WHERE MaNV = @MaNV
    )
    BEGIN
        RAISERROR (N'Nhân viên đã tồn tại trong phiếu nhập',16,1)
        RETURN
    END

    IF EXISTS (
        SELECT *
        FROM TaiKhoan
        WHERE MaNV = @MaNV
    )
    BEGIN
        RAISERROR (N'Nhân viên đã có tài khoản',16,1)
        RETURN
    END

    DELETE FROM NhanVien
    WHERE MaNV = @MaNV
END
GO
--
CREATE PROCEDURE sp_TimNhanVien
@MaNV NVARCHAR(10)
AS
BEGIN
    SELECT * FROM NhanVien WHERE MaNV=@MaNV
END
GO

-- === Khách Hàng === --
CREATE PROCEDURE sp_ThemKhachHang
    @MaKH NVARCHAR(10),
    @TenKH NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @SDT NVARCHAR(15),
    @DiaChi NVARCHAR(200)
AS
BEGIN
    INSERT INTO KhachHang(MaKH, TenKH, GioiTinh, SDT, DiaChi)
    VALUES (@MaKH, @TenKH, @GioiTinh, @SDT, @DiaChi)
END
GO
--
CREATE PROCEDURE sp_SuaKhachHang
    @MaKH NVARCHAR(10),
    @TenKH NVARCHAR(100),
    @GioiTinh NVARCHAR(10),
    @SDT NVARCHAR(15),
    @DiaChi NVARCHAR(200)
AS
BEGIN
    UPDATE KhachHang
    SET TenKH = @TenKH,
        GioiTinh = @GioiTinh,
        SDT = @SDT,
        DiaChi = @DiaChi
    WHERE MaKH = @MaKH
END
GO
--
CREATE PROCEDURE sp_XoaKhachHang
    @MaKH NVARCHAR(10)
AS
BEGIN
    DELETE FROM KhachHang
    WHERE MaKH = @MaKH
END
GO
--
CREATE PROCEDURE sp_TimKiemKhachHang
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM KhachHang
    WHERE MaKH LIKE '%' + @TuKhoa + '%'
       OR TenKH LIKE '%' + @TuKhoa + '%'
END
GO
--
CREATE PROCEDURE sp_LayKhachHang
AS
BEGIN
    SELECT * FROM KhachHang
END
GO

-- === Sản Phẩm === --
CREATE PROCEDURE sp_ThemSanPham
@MaSP NVARCHAR(10), @MaNCC NVARCHAR(10), @MaLoai NVARCHAR(10),
@TenSP NVARCHAR(100), @GiaNhap FLOAT, @GiaBan FLOAT,
@SoLuong INT, @NgaySX DATE, @NgayHH DATE
AS
BEGIN
INSERT INTO SanPham VALUES
(@MaSP,@MaNCC,@MaLoai,@TenSP,@GiaNhap,@GiaBan,@SoLuong,@NgaySX,@NgayHH)
END
GO
--
CREATE PROCEDURE sp_SuaSanPham
@MaSP NVARCHAR(10),
@MaNCC NVARCHAR(10),
@MaLoai NVARCHAR(10),
@TenSP NVARCHAR(100),
@GiaNhap FLOAT,
@GiaBan FLOAT,
@SoLuong INT,
@NgaySX DATE,
@NgayHH DATE
AS
BEGIN
UPDATE SanPham
SET
    MaNCC=@MaNCC,
    MaLoai=@MaLoai,
    TenSP=@TenSP,
    GiaNhap=@GiaNhap,
    GiaBan=@GiaBan,
    SLTon=@SoLuong,
    NgaySX=@NgaySX,
    NgayHH=@NgayHH
WHERE MaSP=@MaSP
END
GO
--
CREATE PROCEDURE sp_XoaSanPham
@MaSP NVARCHAR(10)
AS
BEGIN
    DELETE FROM ChiTietHoaDon
    WHERE MaSP=@MaSP

    DELETE FROM ChiTietPhieuNhap
    WHERE MaSP=@MaSP

    DELETE FROM SanPham
    WHERE MaSP=@MaSP
END
GO
--
CREATE PROCEDURE sp_TimSanPham
@TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM SanPham
    WHERE 
        MaSP LIKE '%' + @TuKhoa + '%'
        OR TenSP LIKE '%' + @TuKhoa + '%'
        OR MaLoai LIKE '%' + @TuKhoa + '%'
        OR MaNCC LIKE '%' + @TuKhoa + '%'
END
GO
--
CREATE PROCEDURE sp_LaySanPham
AS
BEGIN
SELECT * FROM SanPham
END
GO

-- === Hóa Đơn === --
CREATE PROCEDURE sp_ThemHoaDon
@MaHD NVARCHAR(10), @MaNV NVARCHAR(10),
@MaKH NVARCHAR(10), @NgayLap DATE, @MaKM NVARCHAR(10)
AS
BEGIN
INSERT INTO HoaDon VALUES (@MaHD,@MaNV,@MaKH,@NgayLap,0,@MaKM)
END
GO
--
CREATE PROCEDURE sp_SuaHoaDon
@MaHD NVARCHAR(10), @MaNV NVARCHAR(10),
@MaKH NVARCHAR(10), @NgayLap DATE, @MaKM NVARCHAR(10)
AS
BEGIN
UPDATE HoaDon
SET MaNV=@MaNV, MaKH=@MaKH, NgayLap=@NgayLap, MaKM=@MaKM
WHERE MaHD=@MaHD
END
GO
--
CREATE PROCEDURE sp_XoaHoaDon
@MaHD NVARCHAR(10)
AS
BEGIN
DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHD
DELETE FROM HoaDon WHERE MaHD=@MaHD
END
GO
--
CREATE PROCEDURE sp_TimKiemHoaDon
    @TuKhoa NVARCHAR(50)
AS
BEGIN
    SELECT *
    FROM HoaDon
    WHERE 
        MaHD LIKE '%' + @TuKhoa + '%'
        OR MaNV LIKE '%' + @TuKhoa + '%'
        OR MaKH LIKE '%' + @TuKhoa + '%'
        OR MaKM LIKE '%' + @TuKhoa + '%'
END
GO
--
CREATE PROCEDURE sp_LayHoaDon
AS
BEGIN
SELECT * FROM HoaDon
END
GO

-- === Chi Tiết Hóa Đơn === --
CREATE TRIGGER trg_GiamTonKho
ON ChiTietHoaDon
AFTER INSERT
AS
BEGIN
    UPDATE sp
    SET sp.SLTon = sp.SLTon - i.SoLuong
    FROM SanPham sp
    INNER JOIN inserted i ON sp.MaSP = i.MaSP;
END
GO

--
CREATE TRIGGER trg_HoanTonKho
ON ChiTietHoaDon
AFTER DELETE
AS
BEGIN
    UPDATE sp
    SET sp.SLTon = sp.SLTon + d.SoLuong
    FROM SanPham sp
    INNER JOIN deleted d ON sp.MaSP = d.MaSP;
END
GO
--
CREATE TRIGGER trg_CapNhatTonKho
ON ChiTietHoaDon
AFTER UPDATE
AS
BEGIN
    UPDATE sp
    SET sp.SLTon = sp.SLTon + d.SoLuong - i.SoLuong
    FROM SanPham sp
    INNER JOIN inserted i ON sp.MaSP = i.MaSP
    INNER JOIN deleted d ON sp.MaSP = d.MaSP;
END
GO

--
CREATE TRIGGER trg_CheckTonKho
ON ChiTietHoaDon
INSTEAD OF INSERT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM SanPham sp
        JOIN inserted i ON sp.MaSP = i.MaSP
        WHERE sp.SLTon < i.SoLuong
    )
    BEGIN
        RAISERROR (N'Không đủ hàng trong kho!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT INTO ChiTietHoaDon(MaCTHD, MaHD, MaSP, SoLuong, DonGia, ThanhTien)
    SELECT MaCTHD, MaHD, MaSP, SoLuong, DonGia, ThanhTien
    FROM inserted;
END
GO
--

CREATE PROCEDURE sp_ThemChiTietHoaDon
@MaCTHD NVARCHAR(10),
@MaHD NVARCHAR(10),
@MaSP NVARCHAR(10),
@SoLuong INT
AS
BEGIN
    DECLARE @DonGia FLOAT

    SELECT @DonGia = GiaBan
    FROM SanPham
    WHERE MaSP = @MaSP

    INSERT INTO ChiTietHoaDon
    VALUES
    (
        @MaCTHD,
        @MaHD,
        @MaSP,
        @SoLuong,
        @DonGia,
        @SoLuong * @DonGia
    )
END
GO
--

CREATE PROCEDURE sp_SuaChiTietHoaDon
@MaCTHD NVARCHAR(10),
@MaSP NVARCHAR(10),
@SoLuong INT
AS
BEGIN
    DECLARE @DonGia FLOAT

    SELECT @DonGia = GiaBan
    FROM SanPham
    WHERE MaSP = @MaSP

    UPDATE ChiTietHoaDon
    SET
        MaSP = @MaSP,
        SoLuong = @SoLuong,
        DonGia = @DonGia,
        ThanhTien = @SoLuong * @DonGia
    WHERE MaCTHD = @MaCTHD
END
GO
--

CREATE PROCEDURE sp_XoaChiTietHoaDon
@MaCTHD NVARCHAR(10)
AS
BEGIN
DELETE FROM ChiTietHoaDon
WHERE MaCTHD = @MaCTHD
END
GO
--

CREATE PROCEDURE sp_TimChiTietHoaDon
@TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT
        ct.MaCTHD,
        ct.MaHD,
        ct.MaSP,
        sp.TenSP,
        hd.MaKM,
        ct.SoLuong,
        ct.DonGia,
        ct.ThanhTien
    FROM ChiTietHoaDon ct
    JOIN SanPham sp
        ON ct.MaSP = sp.MaSP
    JOIN HoaDon hd
        ON ct.MaHD = hd.MaHD
    WHERE
        ct.MaCTHD LIKE '%' + @TuKhoa + '%'
        OR ct.MaHD LIKE '%' + @TuKhoa + '%'
        OR ct.MaSP LIKE '%' + @TuKhoa + '%'
        OR sp.TenSP LIKE '%' + @TuKhoa + '%'
END
GO
--

CREATE TRIGGER trg_CapNhatTongTienHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE hd
    SET hd.TongTien =
    (
        SELECT ISNULL(SUM(ct.ThanhTien),0)
        FROM ChiTietHoaDon ct
        WHERE ct.MaHD = hd.MaHD
    ) * (1 - ISNULL(km.GiamGia, 0))
    FROM HoaDon hd
    LEFT JOIN KhuyenMai km
        ON hd.MaKM = km.MaKM
    WHERE hd.MaHD IN
    (
        SELECT MaHD FROM inserted
        UNION
        SELECT MaHD FROM deleted
    )
END
GO
--

-- === Loại Sản Phẩm === --
CREATE PROCEDURE sp_LayLoaiSanPham
AS
BEGIN
    SELECT * FROM LoaiSanPham
END
GO
--
CREATE PROCEDURE sp_ThemLoaiSanPham
@MaLoai NVARCHAR(10),
@TenLoai NVARCHAR(100)
AS
BEGIN
    INSERT INTO LoaiSanPham(MaLoai, TenLoai)
    VALUES (@MaLoai, @TenLoai)
END
GO
--
CREATE PROCEDURE sp_SuaLoaiSanPham
@MaLoai NVARCHAR(10),
@TenLoai NVARCHAR(100)
AS
BEGIN
    UPDATE LoaiSanPham
    SET TenLoai = @TenLoai
    WHERE MaLoai = @MaLoai
END
GO
--
CREATE PROCEDURE sp_XoaLoaiSanPham
@MaLoai NVARCHAR(10)
AS
BEGIN
    DELETE FROM SanPham
    WHERE MaLoai=@MaLoai

    DELETE FROM LoaiSanPham
    WHERE MaLoai=@MaLoai
END
GO
--
CREATE PROCEDURE sp_TimKiemLoaiSanPham
@TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM LoaiSanPham
    WHERE
        MaLoai LIKE '%' + @TuKhoa + '%'
        OR TenLoai LIKE '%' + @TuKhoa + '%'
END
GO
--

-- === Nhà Cung Cấp === --
CREATE PROCEDURE sp_LayNhaCungCap
AS
BEGIN
    SELECT * FROM NhaCungCap
END
GO
--
CREATE PROCEDURE sp_ThemNhaCungCap
@MaNCC NVARCHAR(10),
@TenNCC NVARCHAR(100),
@DiaChi NVARCHAR(200),
@SDT NVARCHAR(15),
@Email NVARCHAR(100)
AS
BEGIN
    INSERT INTO NhaCungCap
    VALUES (@MaNCC, @TenNCC, @DiaChi, @SDT, @Email)
END
GO
--
CREATE PROCEDURE sp_SuaNhaCungCap
@MaNCC NVARCHAR(10),
@TenNCC NVARCHAR(100),
@DiaChi NVARCHAR(200),
@SDT NVARCHAR(15),
@Email NVARCHAR(100)
AS
BEGIN
    UPDATE NhaCungCap
    SET TenNCC = @TenNCC,
        DiaChi = @DiaChi,
        SDT = @SDT,
        Email = @Email
    WHERE MaNCC = @MaNCC
END
GO
--
CREATE PROCEDURE sp_XoaNhaCungCap
@MaNCC NVARCHAR(10)
AS
BEGIN
    IF EXISTS (
        SELECT *
        FROM SanPham
        WHERE MaNCC = @MaNCC
    )
    BEGIN
        RAISERROR (N'Không thể xóa vì nhà cung cấp đang có sản phẩm',16,1)
        RETURN
    END

    DELETE FROM NhaCungCap
    WHERE MaNCC = @MaNCC
END
GO
--
CREATE PROCEDURE sp_TimKiemNhaCungCap
@TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM NhaCungCap
    WHERE 
        MaNCC LIKE '%' + @TuKhoa + '%'
        OR TenNCC LIKE '%' + @TuKhoa + '%'
        OR SDT LIKE '%' + @TuKhoa + '%'
        OR DiaChi LIKE '%' + @TuKhoa + '%'
        OR Email LIKE '%' + @TuKhoa + '%'
END
GO
--

-- === Phiếu Nhập === --
CREATE PROCEDURE sp_LayPhieuNhap
AS
BEGIN
    SELECT * FROM PhieuNhap
END
GO
--

CREATE PROCEDURE sp_ThemPhieuNhap
    @MaPN NVARCHAR(10),
    @MaNV NVARCHAR(10),
    @MaNCC NVARCHAR(10),
    @NgayNhap DATE
AS
BEGIN
    INSERT INTO PhieuNhap
    (
        MaPN,
        MaNV,
        MaNCC,
        NgayNhap,
        TongTien
    )
    VALUES
    (
        @MaPN,
        @MaNV,
        @MaNCC,
        @NgayNhap,
        0
    )
END
GO
--

CREATE PROCEDURE sp_SuaPhieuNhap
    @MaPN NVARCHAR(10),
    @MaNV NVARCHAR(10),
    @MaNCC NVARCHAR(10),
    @NgayNhap DATE
AS
BEGIN
    UPDATE PhieuNhap
    SET
        MaNV = @MaNV,
        MaNCC = @MaNCC,
        NgayNhap = @NgayNhap
    WHERE MaPN = @MaPN
END
GO
--

CREATE PROCEDURE sp_XoaPhieuNhap
    @MaPN NVARCHAR(10)
AS
BEGIN
    DELETE FROM PhieuNhap
    WHERE MaPN = @MaPN
END
GO
--

CREATE PROCEDURE sp_TimKiemPhieuNhap
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM PhieuNhap
    WHERE
        MaPN LIKE '%' + @TuKhoa + '%'
        OR MaNV LIKE '%' + @TuKhoa + '%'
        OR MaNCC LIKE '%' + @TuKhoa + '%'
        OR CONVERT(NVARCHAR, NgayNhap, 103)
           LIKE '%' + @TuKhoa + '%'
        OR CAST(TongTien AS NVARCHAR)
           LIKE '%' + @TuKhoa + '%'
END
GO
--

CREATE PROCEDURE sp_LayChiTietPhieuNhap
AS
BEGIN
    SELECT * FROM ChiTietPhieuNhap
END
GO

--
CREATE PROCEDURE sp_ThemChiTietPhieuNhap
    @MaCTPN NVARCHAR(10),
    @MaPN NVARCHAR(10),
    @MaSP NVARCHAR(10),
    @SoLuong INT,
    @GiaNhap FLOAT
AS
BEGIN
    INSERT INTO ChiTietPhieuNhap
    (
        MaCTPN,
        MaPN,
        MaSP,
        SoLuong,
        GiaNhap
    )
    VALUES
    (
        @MaCTPN,
        @MaPN,
        @MaSP,
        @SoLuong,
        @GiaNhap
    )
END
GO
--

-- ================= SỬA CHI TIẾT PHIẾU NHẬP =================

ALTER PROCEDURE sp_SuaChiTietPhieuNhap
    @MaCTPN NVARCHAR(10),
    @MaPN NVARCHAR(10),
    @MaSP NVARCHAR(10),
    @SoLuong INT,
    @GiaNhap FLOAT
AS
BEGIN
    UPDATE ChiTietPhieuNhap
    SET
        MaPN = @MaPN,
        MaSP = @MaSP,
        SoLuong = @SoLuong,
        GiaNhap = @GiaNhap
    WHERE MaCTPN = @MaCTPN
END
GO
--

CREATE PROCEDURE sp_XoaChiTietPhieuNhap
    @MaCTPN NVARCHAR(10)
AS
BEGIN
    DELETE FROM ChiTietPhieuNhap
    WHERE MaCTPN = @MaCTPN
END
GO
--

CREATE PROCEDURE sp_TimChiTietPhieuNhap
    @MaCTPN NVARCHAR(10)
AS
BEGIN
    SELECT *
    FROM ChiTietPhieuNhap
    WHERE MaCTPN LIKE '%' + @MaCTPN + '%'
END
GO
--

-- ================= TRIGGER ChiTietPhieuNhap =================
CREATE TRIGGER trg_ThemChiTietPhieuNhap
ON ChiTietPhieuNhap
AFTER INSERT
AS
BEGIN
    UPDATE SanPham
    SET SanPham.SLTon =
        SanPham.SLTon + i.SoLuong
    FROM SanPham
    INNER JOIN inserted i
        ON SanPham.MaSP = i.MaSP
END
GO
--

CREATE TRIGGER trg_XoaChiTietPhieuNhap
ON ChiTietPhieuNhap
AFTER DELETE
AS
BEGIN
    UPDATE SanPham
    SET SanPham.SLTon =
        SanPham.SLTon - d.SoLuong
    FROM SanPham
    INNER JOIN deleted d
        ON SanPham.MaSP = d.MaSP
END
GO
--

CREATE TRIGGER trg_SuaChiTietPhieuNhap
ON ChiTietPhieuNhap
AFTER UPDATE
AS
BEGIN
    UPDATE SanPham
    SET SanPham.SLTon =
        SanPham.SLTon
        - d.SoLuong
        + i.SoLuong
    FROM SanPham
    INNER JOIN inserted i
        ON SanPham.MaSP = i.MaSP
    INNER JOIN deleted d
        ON SanPham.MaSP = d.MaSP
END
GO
--

-- === Tài Khoản === --
CREATE PROCEDURE sp_LayTaiKhoan
AS
BEGIN
    SELECT * FROM TaiKhoan
END
GO
--
CREATE PROCEDURE sp_ThemTaiKhoan
@TenDangNhap NVARCHAR(50),
@MatKhau NVARCHAR(100),
@MaNV NVARCHAR(10),
@Quyen NVARCHAR(20)
AS
BEGIN
    IF EXISTS (
        SELECT *
        FROM TaiKhoan
        WHERE TenDangNhap = @TenDangNhap
    )
    BEGIN
        RAISERROR (N'Tên đăng nhập đã tồn tại',16,1)
        RETURN
    END

    INSERT INTO TaiKhoan
    VALUES (@TenDangNhap,@MatKhau,@MaNV,@Quyen)
END
GO
--
CREATE PROCEDURE sp_SuaTaiKhoan
@TenDangNhap NVARCHAR(50),
@MatKhau NVARCHAR(100),
@Quyen NVARCHAR(20)
AS
BEGIN
    UPDATE TaiKhoan
    SET
        MatKhau = @MatKhau,
        Quyen = @Quyen
    WHERE TenDangNhap = @TenDangNhap
END
GO
--
CREATE PROCEDURE sp_XoaTaiKhoan
@TenDangNhap NVARCHAR(50)
AS
BEGIN
    DELETE FROM TaiKhoan
    WHERE TenDangNhap = @TenDangNhap
END
GO
--
CREATE PROCEDURE sp_TimKiemTaiKhoan
@TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM TaiKhoan
    WHERE
        TenDangNhap LIKE '%' + @TuKhoa + '%'
        OR MatKhau LIKE '%' + @TuKhoa + '%'
        OR MaNV LIKE '%' + @TuKhoa + '%'
        OR Quyen LIKE '%' + @TuKhoa + '%'
END
GO
--

-- === Thống Kê  === --
CREATE PROCEDURE sp_ThongKeDoanhThuTheoLoaiSP
AS
BEGIN
    SELECT 
        lsp.TenLoai,
        SUM(ct.ThanhTien) AS DoanhThu
    FROM ChiTietHoaDon ct
    INNER JOIN SanPham sp
        ON ct.MaSP = sp.MaSP
    INNER JOIN LoaiSanPham lsp
        ON sp.MaLoai = lsp.MaLoai
    GROUP BY lsp.TenLoai
END
GO
--
CREATE PROCEDURE sp_ThongKeDoanhThuTheoThang
AS
BEGIN
    SELECT 
        MONTH(hd.NgayLap) AS Thang,
        SUM(ct.ThanhTien) AS DoanhThu
    FROM HoaDon hd
    INNER JOIN ChiTietHoaDon ct
        ON hd.MaHD = ct.MaHD
    GROUP BY MONTH(hd.NgayLap)
    ORDER BY Thang
END
GO
--

-- === Báo Cáo === --
CREATE PROCEDURE sp_DemHoaDon
AS
BEGIN
    SELECT COUNT(*) AS SoLuongHoaDon
    FROM HoaDon
END
GO
--
CREATE PROCEDURE sp_TongDoanhThu
AS
BEGIN
    SELECT SUM(ThanhTien) AS TongDoanhThu
    FROM ChiTietHoaDon
END
GO
--
CREATE PROCEDURE sp_LoaiSanPhamBanChayNhat
AS
BEGIN
    SELECT TOP 1
        lsp.TenLoai,
        SUM(ct.SoLuong) AS TongSoLuong
    FROM ChiTietHoaDon ct
    INNER JOIN SanPham sp
        ON ct.MaSP = sp.MaSP
    INNER JOIN LoaiSanPham lsp
        ON sp.MaLoai = lsp.MaLoai
    GROUP BY lsp.TenLoai
    ORDER BY TongSoLuong DESC
END
GO
--
CREATE PROCEDURE sp_LoaiSanPhamBanItNhat
AS
BEGIN
    SELECT TOP 1
        lsp.TenLoai,
        SUM(ct.SoLuong) AS TongSoLuong
    FROM ChiTietHoaDon ct
    INNER JOIN SanPham sp
        ON ct.MaSP = sp.MaSP
    INNER JOIN LoaiSanPham lsp
        ON sp.MaLoai = lsp.MaLoai
    GROUP BY lsp.TenLoai
    ORDER BY TongSoLuong ASC
END
GO
--
CREATE PROCEDURE sp_DoanhThuTheoThang
AS
BEGIN
    SELECT 
        MONTH(hd.NgayLap) AS Thang,
        SUM(ct.ThanhTien) AS DoanhThu
    FROM HoaDon hd
    INNER JOIN ChiTietHoaDon ct
        ON hd.MaHD = ct.MaHD
    GROUP BY MONTH(hd.NgayLap)
    ORDER BY Thang
END
GO