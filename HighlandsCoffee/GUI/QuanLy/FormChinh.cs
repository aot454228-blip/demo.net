using Highlands.BUS;
using HighlandsBanHang.Services;
using HighlandsBanHang.Forms;

namespace HighlandsWinForms.Forms;

// Quản lý dùng lại toàn bộ khung bán hàng và bổ sung ba trang quản trị.
public static class FormChinh
{
    public static FormKhung TaoKhungKeThua()
    {
        PhienLamViec.YeuQuanLy();
        Theme.DiaChiAnh = KetNoiBUS.CauHinh.DiaChiAnh;
        return new FormKhung(
            () => new FormQuanLySanPham(),
            () => new FormQuanLyKhuyenMai(),
            () => new FormThongKe());
    }
}
