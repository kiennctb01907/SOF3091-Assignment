using System.Text.Json;

namespace FirstTests.Data;

/// <summary>Mot dong trong Data/login-validation.json. Ten thuoc tinh phai trung ten khoa JSON.</summary>
public class LoginValidationData
{
    public string MaTC { get; set; } = "";
    public string Ten { get; set; } = "";
    public string Email { get; set; } = "";
    public string LoaiCa { get; set; } = "";     // Thuong | Bien | Loi
    public string LoiEmail { get; set; } = "";   // rong = email hop le, khong duoc bao loi
    public string GhiChu { get; set; } = "";
}

/// <summary>Mot dong trong Data/register-validation.json.</summary>
public class RegisterValidationData
{
    public string MaTC { get; set; } = "";
    public string Ten { get; set; } = "";
    public string Truong { get; set; } = "";       // id cua o nhap
    public string GiaTri { get; set; } = "";
    public string LoaiCa { get; set; } = "";       // Thuong | Bien | Loi
    public string ThongBaoLoi { get; set; } = "";  // rong = hop le
    public string GhiChu { get; set; } = "";
}

/// <summary>Doc file JSON trong thu muc Data thanh danh sach doi tuong.</summary>
public static class DocJson
{
    public static List<T> DanhSach<T>(string tenFile)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", tenFile);
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path))
               ?? throw new InvalidOperationException($"Data/{tenFile} rong hoac sai dinh dang.");
    }
}

/// <summary>Mot dong trong Data/trang.json: mo thang mot duong dan va xem tieu de.</summary>
public class TrangData
{
    public string MaTC { get; set; } = "";
    public string Ten { get; set; } = "";
    public string DuongDan { get; set; } = "";
    public string TieuDe { get; set; } = "";      // tieu de tren tab trinh duyet
    public string TieuDeLon { get; set; } = "";   // chu trong the h1
    public string LoaiCa { get; set; } = "";
    public string GhiChu { get; set; } = "";
}

/// <summary>Mot dong trong Data/lien-ket.json: bam mot lien ket va xem trang mo ra.</summary>
public class LienKetData
{
    public string MaTC { get; set; } = "";
    public string Ten { get; set; } = "";
    public string TrangBatDau { get; set; } = "";       // rong = trang chu
    public string Vung { get; set; } = "";              // header | footer | duong-dan
    public string Href { get; set; } = "";
    public string DuongDanMongDoi { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string LoaiCa { get; set; } = "";
    public string GhiChu { get; set; } = "";
}

/// <summary>Mot dong trong Data/nhom-mon.json: loc bap nuoc theo nhom.</summary>
public class NhomMonData
{
    public string MaTC { get; set; } = "";
    public string Ten { get; set; } = "";
    public int CategoryId { get; set; }
    public string TenNhom { get; set; } = "";
    public string LoaiCa { get; set; } = "";
    public string GhiChu { get; set; } = "";
}
