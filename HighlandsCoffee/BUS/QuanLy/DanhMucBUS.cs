using HighlandsBanHang.Services;
using System;
using System.Collections.Generic;
using System.Data;
using HighlandsWinForms.Models;
namespace Highlands.BUS;

public static class DanhMucBUS
{
    public static DataTable LayTatCa()
    {
        PhienLamViec.YeuQuanLy();
        return global::HighlandsWinForms.Data.DanhMucDAL.LayTatCa();
    }

    public static void Them(string ten)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten);
        global::HighlandsWinForms.Data.DanhMucDAL.Them(ten);
    }

    public static void Sua(long id, string ten)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten);
        global::HighlandsWinForms.Data.DanhMucDAL.Sua(id, ten);
    }

    public static void Xoa(long id)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.DanhMucDAL.Xoa(id);
    }
    private static void KiemTra(string ten)
    {
        if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên danh mục không được để trống");
    }
}
