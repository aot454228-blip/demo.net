using System.Data;
using HighlandsBanHang.Services;
using HighlandsWinForms.Data;
using HighlandsWinForms.Models;

namespace Highlands.BUS;

public static class ThongKeBUS
{
    public static BaoCaoThongKe LayBaoCao(DateTime tu, DateTime den)
    {
        PhienLamViec.YeuQuanLy();
        if (tu.Date > den.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.");
        return ThongKeDAL.LayBaoCao(tu, den);
    }
    public static DataTable BanChay(DateTime tu, DateTime den, int top)
    {
        PhienLamViec.YeuQuanLy();
        if (tu.Date > den.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.");
        return ThongKeDAL.BanChay(tu, den, top);
    }
}
