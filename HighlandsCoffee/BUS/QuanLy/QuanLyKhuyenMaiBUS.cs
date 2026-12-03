using HighlandsBanHang.Services;
using System;
using System.Collections.Generic;
using System.Data;
using HighlandsWinForms.Models;
namespace Highlands.BUS;

public static class QuanLyKhuyenMaiBUS
{
    public static DataTable LayDanhSach(string tuKhoa)
    {
        PhienLamViec.YeuQuanLy();
        return global::HighlandsWinForms.Data.KhuyenMaiDAL.LayDanhSach(tuKhoa);
    }

    public static void Them(KhuyenMai k)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.KhuyenMaiDAL.Them(k);
    }

    public static void Sua(long id, KhuyenMai k)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.KhuyenMaiDAL.Sua(id, k);
    }

    public static void Xoa(long id)
    {
        PhienLamViec.YeuQuanLy();
        global::HighlandsWinForms.Data.KhuyenMaiDAL.Xoa(id);
    }
}
