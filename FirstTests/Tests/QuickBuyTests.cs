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
        Assert.That(new HomePage(driver).NutMuaVeBamDuoc(), Is.False);
    }

    [Test]
    public void ChonPhimNgaySuat_NutMuaVeSang()
    {
        var home = new HomePage(driver);
        home.ChonPhimDauTien();
        home.ChonNgayDauTien();
        home.ChonSuatDauTien();

        Assert.That(home.ChoNutMuaVeSang().NutMuaVeBamDuoc(), Is.True);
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

        Assert.That(home.OSuatBiKhoa(), Is.True);
        Assert.That(home.NutMuaVeBamDuoc(), Is.False);
    }

    [Test]
    public void MuaVeNhanh_MoTrangDatVeDungPhim()
    {
        var home = new HomePage(driver);
        string tenPhim = home.ChonPhimDauTien();
        home.ChonNgayDauTien();
        home.ChonSuatDauTien();

        var trangDatVe = home.ChoNutMuaVeSang().BamMuaVe();

        Assert.That(trangDatVe.LayTieuDe(), Does.Contain(tenPhim));
    }
}
