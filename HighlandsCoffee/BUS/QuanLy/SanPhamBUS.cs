using HighlandsBanHang.Services;
using System;
using System.Collections.Generic;
using System.Data;
using HighlandsWinForms.Models;
namespace Highlands.BUS;

public static class SanPhamBUS
{
    public static DataTable LayDanhSach(string tuKhoa, long? danhMucId)
    {
        PhienLamViec.YeuQuanLy();
        return global::HighlandsWinForms.Data.SanPhamDAL.LayDanhSach(tuKhoa, danhMucId);
    }

    public static void Them(string ten, long gia, long danhMucId, string hinhAnh)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten, gia, danhMucId);
        global::HighlandsWinForms.Data.SanPhamDAL.Them(ten, gia, danhMucId, hinhAnh);
    }

    public static void Sua(long id, string ten, long gia, long danhMucId, string hinhAnh)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten, gia, danhMucId);
        global::HighlandsWinForms.Data.SanPhamDAL.Sua(id, ten, gia, danhMucId, hinhAnh);
    }

    public static void Xoa(long id)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.SanPhamDAL.Xoa(id);
    }
    private static void KiemTra(string ten, long gia, long danhMucId)
    {
        if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên sản phẩm không được để trống");
        if (gia <= 0) throw new Exception("Giá sản phẩm phải lớn hơn 0");
        if (danhMucId <= 0) throw new Exception("Vui lòng chọn danh mục");
    }
}
