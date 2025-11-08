CREATE DATABASE QLSanPham;
GO
USE QLSanPham;
GO

CREATE TABLE Loai (
    MaLoai INT PRIMARY KEY IDENTITY(1,1),
    TenLoai NVARCHAR(50) NOT NULL
);

CREATE TABLE SanPham (
    MaSanPham INT PRIMARY KEY IDENTITY(1,1),
    TenSanPham NVARCHAR(100) NOT NULL,
    HinhAnh NVARCHAR(100),
    Gia FLOAT,
    MoTa NVARCHAR(200),
    MaLoai INT FOREIGN KEY REFERENCES Loai(MaLoai)
);

INSERT INTO Loai (TenLoai) VALUES
(N'Samsung'), (N'Motorola'), (N'LG'), (N'Oppo'), (N'Iphone');

INSERT INTO SanPham (TenSanPham, HinhAnh, Gia, MoTa, MaLoai) VALUES
(N'IphoneX',  'iphonex.jpg', 3000000, N'Không nâng cấp', 5),
(N'IphoneXS', 'iphonexs.jpg', 5000000, N'Không nâng cấp', 5),
(N'Iphone6S', 'iphone6s.jpg', 1500000, N'Không nâng cấp', 5),
(N'Iphone6P', 'iphone6p.jpg', 1000000, N'Không nâng cấp', 5),
(N'Iphone8',  'iphone8.jpg', 1500000, N'Không nâng cấp', 5),
(N'Iphone8P', 'iphone8p.jpg', 1200000, N'Không nâng cấp', 5);
