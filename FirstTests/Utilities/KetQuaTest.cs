using System.Collections.Concurrent;
using FirstTests.Data;

namespace FirstTests.Utilities;

/// <summary>Ket qua mot ca: kich ban, dieu doc duoc tren web, Pass/Fail/Skip, so giay va anh chup neu rot.</summary>
public sealed record DongKetQua(KichBan KichBan, string ThucTe, string KetQua, double Giay, string? Anh);

/// <summary>Noi gom ket qua dung chung cho Excel, HTML va anh PNG, nen ba file luon cung so lieu.</summary>
public static class KetQuaTest
{
    // Nhieu test ghi cung luc khi chay song song
    private static readonly ConcurrentBag<DongKetQua> danhSach = new();

    private static readonly string[] thuTuModule =
        { "Xác thực", "Đăng ký", "Mua vé nhanh", "Phim và lịch chiếu", "Bắp nước", "Điều hướng", "Trang chủ" };

    public static void Them(DongKetQua dong) => danhSach.Add(dong);

    /// <summary>Cac ca nhom theo module, trong moi module sap xep theo ma TC.</summary>
    public static List<(string Module, List<DongKetQua> Ca)> TheoModule() =>
        danhSach.GroupBy(d => d.KichBan.Module)
            .OrderBy(g => { int i = Array.IndexOf(thuTuModule, g.Key); return i < 0 ? int.MaxValue : i; })
            .ThenBy(g => g.Key)
            .Select(g => (g.Key, g.OrderBy(d => d.KichBan.MaTC, StringComparer.Ordinal).ToList()))
            .ToList();

    /// <summary>Thu muc TestResults canh file .slnx; khong thay .slnx thi nam trong thu muc bin.</summary>
    public static string ThuMucBaoCao()
    {
        string goc = AppContext.BaseDirectory;
        for (var d = new DirectoryInfo(goc); d != null; d = d.Parent)
        {
            if (d.GetFiles("*.slnx").Length == 0) continue;
            goc = d.FullName;
            break;
        }
        return Directory.CreateDirectory(Path.Combine(goc, "TestResults")).FullName;
    }
}
