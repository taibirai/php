USE QuanLyPhanPhoi;
GO

CREATE VIEW vw_NhaCungCapCoSDT AS
SELECT MaNCC, TenNCC, Magiaodich, Dienthoai
FROM Nhacungcap
WHERE Dienthoai IS NOT NULL;
GO

CREATE PROCEDURE proc_TimKiemNhaCungCapTheoTen
    @TenNCC NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT MaNCC, TenNCC, Magiaodich, Dienthoai
    FROM Nhacungcap
    WHERE TenNCC LIKE N'%' + @TenNCC + N'%';
END;
GO

CREATE PROCEDURE proc_CapNhatDonGiaSanPham
    @MaSP INT,
    @DonGiaMoi DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Dondathang
    SET Dongia = @DonGiaMoi
    WHERE MaSP = @MaSP;
    
    SELECT @@ROWCOUNT AS 'SoLuongBanGhiCapNhat';
END;
GO

CREATE TRIGGER trg_KiemTraSanPhamTonTai
ON Dondathang
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if all products in the insert exist in the Sanpham table
    IF EXISTS (
        SELECT i.MaSP 
        FROM inserted i
        LEFT JOIN Sanpham s ON i.MaSP = s.MaSP
        WHERE s.MaSP IS NULL
    )
    BEGIN
        RAISERROR('Không thể đặt hàng sản phẩm chưa có trong danh sách!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- If all products exist, proceed with the insert
    INSERT INTO Dondathang (MaSP, TenSP, Soluong, Dongia, MaNCC)
    SELECT MaSP, TenSP, Soluong, Dongia, MaNCC
    FROM inserted;
END;
GO

CREATE TRIGGER trg_CapNhatTongTien
ON Dondathang
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Return the records with calculated total amounts for display in the UI
    SELECT 
        i.MaSP,
        i.TenSP,
        i.Soluong,
        i.Dongia,
        i.MaNCC,
        (i.Dongia * i.Soluong) AS TongTien
    FROM inserted i;
END;

