using HighlandsBanHang.Services;
using System;
using System.Collections.Generic;
using System.Data;
using HighlandsWinForms.Models;
namespace Highlands.BUS;

public static class ToppingBUS
{
    public static DataTable LayTatCa()
    {
        PhienLamViec.YeuQuanLy();
        return global::HighlandsWinForms.Data.ToppingDAL.LayTatCa();
    }

    public static void Them(string ten, long gia, string hinhAnh)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten, gia);
        global::HighlandsWinForms.Data.ToppingDAL.Them(ten, gia, hinhAnh);
    }

    public static void Sua(long id, string ten, long gia, string hinhAnh)
    {
        PhienLamViec.YeuQuanLy();
        KiemTra(ten, gia);
        global::HighlandsWinForms.Data.ToppingDAL.Sua(id, ten, gia, hinhAnh);
    }

    public static void Xoa(long id)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.ToppingDAL.Xoa(id);
    }
    private static void KiemTra(string ten, long gia)
    {
        if (string.IsNullOrWhiteSpace(ten)) throw new Exception("Tên topping không được để trống");
        if (gia < 0) throw new Exception("Giá topping không được âm");
    }
}
