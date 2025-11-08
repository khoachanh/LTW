CREATE DATABASE QLBanSach;
GO
USE QLBanSach;
GO

CREATE TABLE ChuDe (
    MaCD INT IDENTITY(1,1) PRIMARY KEY,
    TenChuDe NVARCHAR(50) NOT NULL
);

CREATE TABLE NhaXuatBan (
    MaNXB INT IDENTITY(1,1) PRIMARY KEY,
    TenNXB NVARCHAR(50),
    DiaChi NVARCHAR(100),
    DienThoai VARCHAR(15)
);
CREATE TABLE Sach (
    MaSach INT IDENTITY(1,1) PRIMARY KEY,
    TenSach NVARCHAR(100),
    DonGia DECIMAL(18,2),
    AnhBia NVARCHAR(100),
    MoTa NVARCHAR(MAX),
    MaCD INT,
    MaNXB INT,
    SoLuongTon INT DEFAULT 0,
    FOREIGN KEY (MaCD) REFERENCES ChuDe(MaCD),
    FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
);
CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100),
    TaiKhoan NVARCHAR(50),
    MatKhau NVARCHAR(50),
    DiaChi NVARCHAR(200),
    DienThoai VARCHAR(15),
    Email NVARCHAR(100)
);
CREATE TABLE DonHang (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT,
    NgayDat DATE,
    NgayGiao DATE NULL,
    DaThanhToan BIT DEFAULT 0,
    TinhTrangGiaoHang NVARCHAR(50),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
CREATE TABLE ChiTietDonHang (
    MaDonHang INT,
    MaSach INT,
    SoLuong INT,
    DonGia DECIMAL(18,2),
    PRIMARY KEY (MaDonHang, MaSach),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);
INSERT INTO ChuDe (TenChuDe)
VALUES 
(N'Lập trình'),
(N'Thiết kế đồ họa'),
(N'Tiếng Anh CNTT'),
(N'Khoa học máy tính');
INSERT INTO NhaXuatBan (TenNXB, DiaChi, DienThoai)
VALUES
(N'NXB Trẻ', N'12 Nguyễn Huệ, TP.HCM', '0281234567'),
(N'NXB Lao Động', N'22 Hai Bà Trưng, TP.HCM', '0289876543');
INSERT INTO Sach (TenSach, DonGia, AnhBia, MoTa, MaCD, MaNXB, SoLuongTon)
VALUES
(N'Lập trình C# cơ bản', 85000, 'hinh1.jpg', N'Sách học C# cho người mới bắt đầu', 1, 1, 20),
(N'Thiết kế Photoshop', 95000, 'hinh2.jpg', N'Hướng dẫn chi tiết Photoshop từ A-Z', 2, 2, 15),
(N'Tiếng Anh chuyên ngành IT', 78000, 'hinh3.jpg', N'Trọn bộ từ vựng tiếng Anh CNTT', 3, 1, 10);
INSERT INTO KhachHang (HoTen, TaiKhoan, MatKhau, DiaChi, DienThoai, Email)
VALUES
(N'Nguyễn Văn A', N'user1', N'123', N'12 Lý Thường Kiệt, HN', '0909123456', 'a@gmail.com'),
(N'Trần Thị B', N'user2', N'123', N'22 Lê Lợi, HCM', '0909988776', 'b@gmail.com');

delete from Sach;