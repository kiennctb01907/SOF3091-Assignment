namespace FirstTests.Data;

/// <summary>
/// Kich ban kiem thu cua mot ca (cac cot dau vao trong file Excel).
/// Ca thuong doc tu Data/kich-ban.json; ca data-driven lay tu JSON du lieu hoac bang Account.
/// </summary>
public class KichBan
{
    public string Ham { get; set; } = "";          // ten ham test, chi dung de tim trong kich-ban.json
    public string Module { get; set; } = "Khác";
    public string MaTC { get; set; } = "";
    public string TenTC { get; set; } = "";
    public string DieuKien { get; set; } = "";
    public string BuocThucHien { get; set; } = "";
    public string DuLieuVao { get; set; } = "";
    public string MongDoi { get; set; } = "";
    public string Loai { get; set; } = "Chức năng";
    public string UuTien { get; set; } = "Trung bình";

    private static readonly Lazy<Dictionary<string, KichBan>> tuFile =
        new(() => DocJson.DanhSach<KichBan>("kich-ban.json").ToDictionary(k => k.Ham));

    /// <summary>Tim kich ban cua ca dang chay. Khong nem loi, de ca nao cung co mot dong trong Excel.</summary>
    public static KichBan Lay(string tenTest, string? tenHam, object?[] thamSo)
    {
        try
        {
            switch (thamSo.FirstOrDefault())
            {
                case LoginValidationData d: return TuDangNhap(d);
                case RegisterValidationData d: return TuDangKy(d);
                case TrangData d: return TuTrang(d);
                case LienKetData d: return TuLienKet(d);
                case NhomMonData d: return TuNhomMon(d);
                case string ma when ma.Length > 0: return TuTaiKhoan(AccountDb.Lay(ma));
            }
            if (tenHam != null && tuFile.Value.TryGetValue(tenHam, out var kb)) return kb;
        }
        catch (Exception e)
        {
            Utilities.Log.Warn($"Khong doc duoc kich ban: {e.Message}");
        }
        return new KichBan { MaTC = tenTest, TenTC = tenTest };
    }

    private static KichBan TuTaiKhoan(AccountData a) => new()
    {
        Module = "Xác thực",
        MaTC = a.MaTC,
        TenTC = a.TenTC,
        DieuKien = a.DieuKien,
        BuocThucHien = "1. Mở /Login/Login\n2. Nhập email và mật khẩu lấy từ bảng Account\n3. Bấm Đăng nhập",
        // Khong bao gio ghi mat khau that ra file
        DuLieuVao = $"Email = {HienChu(a.Email)}\nMật khẩu = {(a.MatKhau.Length == 0 ? "(trống)" : "***")}",
        MongDoi = a.ThanhCong
            ? $"Đăng nhập được, mở trang {a.TrangMongDoi}\nTiêu đề: {a.TieuDeMongDoi}"
            : $"Ở lại trang đăng nhập\nThông báo: {a.ThongBaoMongDoi}",
        Loai = a.Loai,
        UuTien = a.UuTien
    };

    private static KichBan TuDangNhap(LoginValidationData d) => new()
    {
        Module = "Xác thực",
        MaTC = d.MaTC,
        TenTC = $"Kiểm tra form đăng nhập khi thiếu mật khẩu: {d.Ten}",
        DieuKien = "Chưa đăng nhập",
        BuocThucHien = "1. Mở /Login/Login\n2. Nhập email, bỏ trống mật khẩu\n3. Bấm Đăng nhập",
        DuLieuVao = $"Email = {HienChu(d.Email)}\nMật khẩu = (trống)",
        MongDoi = $"Lỗi email: {HienLoi(d.LoiEmail)}\nLỗi mật khẩu: Bạn chưa nhập mật khẩu.",
        Loai = LoaiCa(d.LoaiCa)
    };

    private static KichBan TuDangKy(RegisterValidationData d) => new()
    {
        Module = "Đăng ký",
        MaTC = d.MaTC,
        TenTC = $"Kiểm tra dữ liệu đăng ký: {d.Ten}",
        DieuKien = "Chưa đăng nhập",
        BuocThucHien = $"1. Mở /Login/Register\n2. Nhập ô {d.Truong}\n3. Bấm Tab để rời ô (không gửi form)",
        DuLieuVao = $"{d.Truong} = {HienChu(d.GiaTri)}",
        MongDoi = $"Lỗi ô {d.Truong}: {HienLoi(d.ThongBaoLoi)}",
        Loai = LoaiCa(d.LoaiCa)
    };

    private static KichBan TuTrang(TrangData d) => new()
    {
        Module = "Điều hướng",
        MaTC = d.MaTC,
        TenTC = $"Mở thẳng đường dẫn: {d.Ten}",
        DieuKien = "Web đang chạy",
        BuocThucHien = $"1. Mở /{d.DuongDan}\n2. Đọc tiêu đề tab và tiêu đề lớn",
        DuLieuVao = $"URL = /{d.DuongDan}",
        MongDoi = $"Tiêu đề: {d.TieuDe}\nTiêu đề lớn: {d.TieuDeLon}",
        Loai = LoaiCa(d.LoaiCa)
    };

    private static KichBan TuLienKet(LienKetData d) => new()
    {
        Module = "Điều hướng",
        MaTC = d.MaTC,
        TenTC = $"Bấm liên kết: {d.Ten}",
        DieuKien = "Web đang chạy",
        BuocThucHien = $"1. Mở /{d.TrangBatDau}\n2. Bấm liên kết {d.Href} ở vùng {d.Vung}",
        DuLieuVao = $"Liên kết = {d.Href}",
        MongDoi = $"Mở {d.DuongDanMongDoi}\nTiêu đề: {d.TieuDe}",
        Loai = LoaiCa(d.LoaiCa)
    };

    private static KichBan TuNhomMon(NhomMonData d) => new()
    {
        Module = "Bắp nước",
        MaTC = d.MaTC,
        TenTC = $"Lọc nhóm {d.TenNhom}",
        DieuKien = $"Có món trong nhóm {d.TenNhom}",
        BuocThucHien = $"1. Mở /menu\n2. Đếm số món\n3. Bấm {d.TenNhom}\n4. Đếm lại và xem giá",
        DuLieuVao = $"Nhóm = {d.TenNhom}",
        MongDoi = "Nhóm được đánh dấu, có món nhưng ít hơn lúc đầu, giá nào cũng có ₫",
        Loai = LoaiCa(d.LoaiCa)
    };

    public static string HienChu(string s) => s.Length == 0 ? "(trống)" : s;
    public static string HienLoi(string s) => s.Length == 0 ? "(không có)" : s;

    private static string LoaiCa(string loai) => loai switch
    {
        "Thuong" => "Ca thường",
        "Bien" => "Ca biên",
        "Loi" => "Ca lỗi",
        _ => loai
    };
}
