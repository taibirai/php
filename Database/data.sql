USE QuanLyPhanPhoi;
GO

INSERT INTO Nhacungcap (TenNCC, Magiaodich, Dienthoai)
VALUES 
(N'Nhà Cung Cấp A', N'MGD001', N'0901234567'),
(N'Nhà Cung Cấp B', N'MGD002', N'0912345678'),
(N'Nhà Cung Cấp C', N'MGD003', N'0923456789'),
(N'Nhà Cung Cấp D', N'MGD004', N'0934567890'),
(N'Nhà Cung Cấp E', N'MGD005', N'0945678901'),
(N'Nhà Cung Cấp F', N'MGD006', N'0956789012'),
(N'Nhà Cung Cấp G', N'MGD007', N'0967890123'),
(N'Nhà Cung Cấp H', N'MGD008', N'0978901234'),
(N'Nhà Cung Cấp I', N'MGD009', N'0989012345'),
(N'Nhà Cung Cấp J', N'MGD010', N'0990123456');
GO

INSERT INTO Sanpham (TenSP, MaNCC)
VALUES 
(N'Sản phẩm 1', 1),
(N'Sản phẩm 2', 2),
(N'Sản phẩm 3', 3),
(N'Sản phẩm 4', 4),
(N'Sản phẩm 5', 5),
(N'Sản phẩm 6', 6),
(N'Sản phẩm 7', 7),
(N'Sản phẩm 8', 8),
(N'Sản phẩm 9', 9),
(N'Sản phẩm 10', 10);
GO

INSERT INTO Dondathang (MaSP, TenSP, Soluong, Dongia, MaNCC)
VALUES 
(1, N'Sản phẩm 1', 10, 100000, 1),
(2, N'Sản phẩm 2', 20, 200000, 2),
(3, N'Sản phẩm 3', 15, 150000, 3),
(4, N'Sản phẩm 4', 12, 120000, 4),
(5, N'Sản phẩm 5', 25, 250000, 5),
(6, N'Sản phẩm 6', 30, 300000, 6),
(7, N'Sản phẩm 7', 18, 180000, 7),
(8, N'Sản phẩm 8', 22, 220000, 8),
(9, N'Sản phẩm 9', 16, 160000, 9),
(10, N'Sản phẩm 10', 28, 280000, 10);
GO
