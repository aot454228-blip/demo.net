using System.Data;
using Microsoft.Data.SqlClient;
using HighlandsWinForms.Models;

namespace HighlandsWinForms.Data;

public static class ThongKeDAL
{
    public static BaoCaoThongKe LayBaoCao(DateTime tu, DateTime den)
    {
        using var conn = new SqlConnection(Database.ChuoiKetNoi);
        conn.Open();
        // Cùng một giao dịch đọc để số tổng và hai bảng cùng phản ánh một tập dữ liệu.
        using var tran = conn.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            const string dieuKien = "ngay_dat >= @tu AND ngay_dat < @den";
            using var tong = new SqlCommand(
                "SELECT COALESCE(SUM(tong_tien), 0) FROM don_hang WHERE " + dieuKien, conn, tran);
            GanKhoangNgay(tong, tu, den);
            long doanhThu = Convert.ToInt64(tong.ExecuteScalar());

            using var ngay = new SqlCommand(
                "SELECT CAST(ngay_dat AS date) AS ngay, SUM(tong_tien) AS tien FROM don_hang WHERE "
                + dieuKien + " GROUP BY CAST(ngay_dat AS date) ORDER BY ngay", conn, tran);
            GanKhoangNgay(ngay, tu, den);
            var dt = new DataTable();
            using (var adapter = new SqlDataAdapter(ngay)) adapter.Fill(dt);

            DataTable bc = DocBanChay(conn, tran, tu, den, 5);
            tran.Commit();
            return new BaoCaoThongKe { TongDoanhThu = doanhThu, DoanhThu = dt, BanChay = bc };
        }
        catch
        {
            try { tran.Rollback(); } catch { }
            throw;
        }
    }

    public static DataTable BanChay(DateTime tu, DateTime den, int top)
    {
        using var conn = new SqlConnection(Database.ChuoiKetNoi);
        conn.Open();
        return DocBanChay(conn, null, tu, den, top);
    }

    private static DataTable DocBanChay(SqlConnection conn, SqlTransaction tran,
        DateTime tu, DateTime den, int soMon)
    {
        using var top = new SqlCommand(
            "SELECT TOP (@top) s.id, s.ten, SUM(c.so_luong) AS so_luong, "
            + "SUM(c.so_luong * c.don_gia) AS doanh_thu "
            + "FROM chi_tiet_don_hang c JOIN san_pham s ON s.id = c.san_pham_id "
            + "JOIN don_hang d ON d.id = c.don_hang_id "
            + "WHERE d.ngay_dat >= @tu AND d.ngay_dat < @den "
            + "GROUP BY s.id, s.ten ORDER BY SUM(c.so_luong) DESC, s.id", conn, tran);
        top.Parameters.Add("@top", SqlDbType.Int).Value = Math.Clamp(soMon, 1, 50);
        GanKhoangNgay(top, tu, den);
        var bc = new DataTable();
        using (SqlDataReader reader = top.ExecuteReader()) bc.Load(reader);
        return bc;
    }

    private static void GanKhoangNgay(SqlCommand cmd, DateTime tu, DateTime den)
    {
        cmd.Parameters.Add("@tu", SqlDbType.Date).Value = tu.Date;
        cmd.Parameters.Add("@den", SqlDbType.Date).Value = den.Date.AddDays(1);
    }
}
