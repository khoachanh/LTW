-- Tạo database
CREATE DATABASE QuanLyBanHang;
GO

USE QuanLyBanHang;
GO

-- 1️⃣ Bảng Khách Hàng
CREATE TABLE tblKhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenKH NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SoDienThoai VARCHAR(15),
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(50) NOT NULL
);
GO

-- 2️⃣ Bảng Sản Phẩm
CREATE TABLE tblSanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    HinhAnh NVARCHAR(200),
    MoTa NVARCHAR(MAX),
    SoLuongTon INT DEFAULT 0
);
GO

-- 3️⃣ Bảng Hóa Đơn
CREATE TABLE tblHoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    NgayHoaDon DATETIME DEFAULT GETDATE(),
    MaKH INT NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES tblKhachHang(MaKH)
        ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- 4️⃣ Bảng Chi Tiết Hóa Đơn
CREATE TABLE tblChiTiet (
    MaHD INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES tblHoaDon(MaHoaDon),
    FOREIGN KEY (MaSP) REFERENCES tblSanPham(MaSP)
);
GO

-- Thêm khách hàng
INSERT INTO tblKhachHang (TenKH, DiaChi, SoDienThoai, TenDangNhap, MatKhau) VALUES 
(N'Nguyễn Văn A', N'Hà Nội', '0901234567', 'nguyenvana', '123'),
(N'Trần Thị B', N'Hồ Chí Minh', '0909876543', 'tranthib', 'abc');

-- Thêm dữ liệu mẫu cho bảng Sản phẩm (Sách)
INSERT INTO tblSanPham (TenSP, DonGia, HinhAnh, MoTa, SoLuongTon) VALUES 
(N'Đắc Nhân Tâm', 85000, N'dacnhantam.jpg', N'Sách kỹ năng sống nổi tiếng của Dale Carnegie giúp hoàn thiện bản thân.', 120),
(N'Tuổi Trẻ Đáng Giá Bao Nhiêu', 75000, N'tuoitredanggiabaonhieu.jpg', N'Truyền cảm hứng cho người trẻ sống có mục tiêu và khát vọng.', 100),
(N'7 Thói Quen Hiệu Quả', 99000, N'7thoiquenhieuqua.jpg', N'Sách phát triển bản thân kinh điển của Stephen R. Covey.', 80),
(N'Không Gia Đình', 65000, N'khonggiadinh.jpg', N'Tiểu thuyết nhân văn sâu sắc của Hector Malot, kể về hành trình của cậu bé Rémi.', 60),
(N'Lập Trình Python Cơ Bản', 115000, N'pythoncoban.jpg', N'Sách hướng dẫn học ngôn ngữ Python từ cơ bản đến nâng cao.', 50);
