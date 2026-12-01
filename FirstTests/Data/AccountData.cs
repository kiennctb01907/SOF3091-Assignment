using FirstTests.Config;
using Microsoft.Data.SqlClient;

namespace FirstTests.Data;

/// <summary>Mot dong trong bang dbo.Account cua CSDL test (dataInput cua cac ca dang nhap).</summary>
public class AccountData
{
    public string MaTC { get; init; } = "";
    public string TenTC { get; init; } = "";
    public string DieuKien { get; init; } = "";
    public string Email { get; init; } = "";
    public string MatKhau { get; init; } = "";
    public bool ThanhCong { get; init; }            // true: phai mo duoc trang chinh cua vai tro
    public string TrangMongDoi { get; init; } = ""; // duong dan, vi du /pos/index
    public string TieuDeMongDoi { get; init; } = "";
    public string ThongBaoMongDoi { get; init; } = "";
    public string Loai { get; init; } = "";
    public string UuTien { get; init; } = "";
}

/// <summary>Doc bang Account tu SQL Server. Chuoi ket noi lay tu khoa AccountDb trong appsettings.json.</summary>
public static class AccountDb
{
    private static readonly Lazy<List<AccountData>> cache = new(DocBang);

    /// <summary>Chi doc mot lan cho ca phien chay, an toan khi chay song song.</summary>
    public static IReadOnlyList<AccountData> DanhSach() => cache.Value;

    public static AccountData Lay(string maTC) =>
        DanhSach().FirstOrDefault(a => a.MaTC == maTC)
        ?? throw new InvalidOperationException($"Bang Account khong co ca '{maTC}' dang bat.");

    private static List<AccountData> DocBang()
    {
        const string sql = """
            SELECT MaTC, TenTC, DieuKien, Email, MatKhau, ThanhCong, TrangMongDoi, TieuDeMongDoi,
                   ThongBaoMongDoi, Loai, UuTien
            FROM dbo.Account
            WHERE KichHoat = 1
            ORDER BY MaTC
            """;

        using var conn = new SqlConnection(ConfigReader.Load().AccountDb);
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();

        var ds = new List<AccountData>();
        while (r.Read())
        {
            ds.Add(new AccountData
            {
                MaTC = r.GetString(0),
                TenTC = r.GetString(1),
                DieuKien = r.GetString(2),
                Email = r.GetString(3),
                MatKhau = r.GetString(4),
                ThanhCong = r.GetBoolean(5),
                TrangMongDoi = r.GetString(6),
                TieuDeMongDoi = r.GetString(7),
                ThongBaoMongDoi = r.GetString(8),
                Loai = r.GetString(9),
                UuTien = r.GetString(10)
            });
        }

        return ds.Count > 0
            ? ds
            : throw new InvalidOperationException("Bang Account khong co ca nao dang bat. Hay chay tools/TaoBangAccount.ps1.");
    }
}
