using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>Xem phim, lich chieu va bap nuoc. Chi doc du lieu, khong thay doi gi tren web.</summary>
[TestFixture, Category("Browse")]
public class MovieTests : BaseTest
{
    [Test]
    public void MoPhimDauTien_TrangChiTietDungTenPhim()
    {
        var trangPhim = new MoviesPage(driver).MoTabDangChieu();
        string tenTrongDanhSach = trangPhim.LayTenPhimDauTien();

        var chiTiet = trangPhim.MoPhimDauTien();

        Assert.That(chiTiet.LayTenPhim(), Is.EqualTo(tenTrongDanhSach));
    }

    [Test]
    public void TabDangChieu_SoPhimKhopVoiSoTrenTab()
    {
        var trangPhim = new MoviesPage(driver).MoTabDangChieu();

        Assert.That(trangPhim.DemPhim(), Is.EqualTo(trangPhim.LaySoPhimTrenTab()));
    }

    [Test]
    public void LichChieu_ChonNgayThuHai_NgayDoDuocDanhDau()
    {
        var lichChieu = new ShowtimesPage(driver).MoTrang();
        Assert.That(lichChieu.DemSoNgay(), Is.EqualTo(7));

        // Khong viet cung ngay vi lich chieu doi moi ngay
        string ngay = lichChieu.ChonNgay(1);

        Assert.That(lichChieu.LayNgayDangChon(), Is.EqualTo(ngay));
    }

    [Test]
    public void BapNuoc_LocNhomCombo_ItMonHonVaGiaCoDonViDong()
    {
        var menu = new MenuPage(driver).MoTrang();
        int tatCa = menu.DemMon();

        menu.LocNhomCombo();

        Assert.That(menu.LayNhomDangChon(), Is.EqualTo("Combo"));
        Assert.That(menu.DemMon(), Is.LessThan(tatCa));
        Assert.That(menu.LayDanhSachGia(), Has.All.EndsWith("₫"));
    }
}
