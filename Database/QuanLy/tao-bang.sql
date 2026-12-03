-- Ràng buộc tùy chọn cho CSDL HighlandsDB; không xóa dữ liệu.
USE HighlandsDB;
GO
-- ===== Ràng buộc UNIQUE (chống trùng khi 2 người thêm cùng lúc) =====
-- Mỗi mục: nếu dữ liệu đang trùng thì chỉ in cảnh báo, hãy xóa/sửa dòng trùng rồi chạy lại.
SET QUOTED_IDENTIFIER ON;
GO

IF EXISTS (SELECT 1 FROM danh_muc GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'danh_muc.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_danh_muc_ten' AND object_id = OBJECT_ID('danh_muc'))
    CREATE UNIQUE INDEX UX_danh_muc_ten ON danh_muc(ten);
GO

IF EXISTS (SELECT 1 FROM topping GROUP BY ten HAVING COUNT(*) > 1)
    PRINT N'topping.ten đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_topping_ten' AND object_id = OBJECT_ID('topping'))
    CREATE UNIQUE INDEX UX_topping_ten ON topping(ten);
GO

IF EXISTS (SELECT 1 FROM san_pham GROUP BY ten, danh_muc_id HAVING COUNT(*) > 1)
    PRINT N'san_pham (ten, danh_muc_id) đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_san_pham_ten_dm' AND object_id = OBJECT_ID('san_pham'))
    CREATE UNIQUE INDEX UX_san_pham_ten_dm ON san_pham(ten, danh_muc_id);
GO

-- Mã khuyến mãi được phép để trống (NULL) nên dùng filtered index, chỉ bắt trùng khi có mã
IF EXISTS (SELECT 1 FROM khuyen_mai WHERE ma IS NOT NULL GROUP BY ma HAVING COUNT(*) > 1)
    PRINT N'khuyen_mai.ma đang có dữ liệu trùng - chưa thêm UNIQUE';
ELSE IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_khuyen_mai_ma' AND object_id = OBJECT_ID('khuyen_mai'))
    CREATE UNIQUE INDEX UX_khuyen_mai_ma ON khuyen_mai(ma) WHERE ma IS NOT NULL;
GO
