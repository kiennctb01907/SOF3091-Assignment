using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Y2 (luong thu hai) - khung "Mua ve nhanh" tren trang chu: chon phim, ngay, suat roi mo trang dat ve.
/// Dung lai o trang dat ve, khong chon ghe va khong dat ve.
/// Luu y: web phai con suat chieu, het suat thi 2 ca chon suat se bao loi het thoi gian cho.
/// </summary>
[TestFixture, Category("QuickBuy")]
public class QuickBuyTests : BaseTest
{
    [Test]
    public void ChuaChonGi_NutMuaVeBiKhoa()
    {
        bool bamDuoc = new HomePage(driver).NutMuaVeBamDuoc();
        thucTe = $"Nút Mua vé {(bamDuoc ? "bấm được" : "bị khóa")}";

        Assert.That(bamDuoc, Is.False);
    }

    [Test]
    public void ChonPhimNgaySuat_NutMuaVeSang()
    {
        var home = new HomePage(driver);
        string phim = home.ChonPhimDauTien();
        string ngay = home.ChonNgayDauTien();
        string suat = home.ChonSuatDauTien();
        bool bamDuoc = home.ChoNutMuaVeSang().NutMuaVeBamDuoc();
        thucTe = $"Đã chọn: {phim}, {ngay}, {suat}\nNút Mua vé {(bamDuoc ? "bấm được" : "bị khóa")}";

        Assert.That(bamDuoc, Is.True);
    }

    /// <summary>Y7 - ca do AI de xuat va viet ban nhap, da doi chieu voi trang that.</summary>
    [Test]
    public void DoiPhimSauKhiChonDu_PhaiChonLaiNgaySuat()
    {
        var home = new HomePage(driver);
        home.ChonPhimDauTien();
        home.ChonNgayDauTien();
        home.ChonSuatDauTien();
        home.ChoNutMuaVeSang();

        home.ChonPhimThuHai();

        bool suatKhoa = home.OSuatBiKhoa(), bamDuoc = home.NutMuaVeBamDuoc();
        thucTe = $"Ô Suất {(suatKhoa ? "bị khóa" : "không bị khóa")}, nút Mua vé {(bamDuoc ? "bấm được" : "bị khóa")}";

        Assert.That(suatKhoa, Is.True);
        Assert.That(bamDuoc, Is.False);
    }

    [Test]
    public void MuaVeNhanh_MoTrangDatVeDungPhim()
    {
        var home = new HomePage(driver);
        string tenPhim = home.ChonPhimDauTien();
        home.ChonNgayDauTien();
        home.ChonSuatDauTien();

        var trangDatVe = home.ChoNutMuaVeSang().BamMuaVe();

        string tieuDe = trangDatVe.LayTieuDe();
        thucTe = $"Phim đã chọn: {tenPhim}\nTiêu đề: {tieuDe}";

        Assert.That(tieuDe, Does.Contain(tenPhim));
    }
}
