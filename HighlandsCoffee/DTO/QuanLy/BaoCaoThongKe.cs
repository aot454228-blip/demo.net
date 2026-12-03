using System.Data;

namespace HighlandsWinForms.Models;

public sealed class BaoCaoThongKe
{
    public long TongDoanhThu { get; set; }
    public DataTable DoanhThu { get; set; }
    public DataTable BanChay { get; set; }
}
