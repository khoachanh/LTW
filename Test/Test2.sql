CREATE DATABASE QL_PhongBan;
GO

USE QL_PhongBan;
GO

CREATE TABLE PhongBan (
    MaPhong INT PRIMARY KEY,
    TenPhong NVARCHAR(100)
);

CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY,
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(5),
    ThanhPho NVARCHAR(50),
    MaPhong INT FOREIGN KEY REFERENCES PhongBan(MaPhong)
);

-- Dữ liệu mẫu
INSERT INTO PhongBan VALUES
(1, N'Khoa CNTT'),
(2, N'Khoa Ngoại Ngữ'),
(3, N'Khoa Tài Chính'),
(4, N'Khoa Thực Phẩm'),
(5, N'Phòng Đào Tạo');

INSERT INTO NhanVien VALUES
(1, N'Nguyễn Văn A', N'Nam', N'Hà Nội', 1),
(2, N'Lê Thị B', N'Nữ', N'HCM', 1),
(3, N'Đinh Duy Minh', N'Nam', N'Thái Bình', 2),
(4, N'Ngô Thị Nguyệt', N'Nữ', N'Long An', 2);
