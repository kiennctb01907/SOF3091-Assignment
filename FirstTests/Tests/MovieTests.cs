using FirstTests.Core;
using FirstTests.Data;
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

        string tenChiTiet = chiTiet.LayTenPhim();
        thucTe = $"Trong danh sách: {tenTrongDanhSach}\nTrang chi tiết: {tenChiTiet}";

        Assert.That(tenChiTiet, Is.EqualTo(tenTrongDanhSach));
    }

    [Test]
    public void TabDangChieu_SoPhimKhopVoiSoTrenTab()
    {
        var trangPhim = new MoviesPage(driver).MoTabDangChieu();

        int soPhim = trangPhim.DemPhim(), soTrenTab = trangPhim.LaySoPhimTrenTab();
        thucTe = $"Đếm được {soPhim} phim, trên tab ghi {soTrenTab}";

        Assert.That(soPhim, Is.EqualTo(soTrenTab));
    }

    /// <summary>Tab Sap chieu co the khong co phim nao; so phim van phai khop voi so tren tab.</summary>
    [Test]
    public void TabSapChieu_SoPhimKhopVoiSoTrenTab()
    {
        var trangPhim = new MoviesPage(driver).MoTabSapChieu();

        int soPhim = trangPhim.DemPhimCoTheRong(), soTrenTab = trangPhim.LaySoPhimTrenTab();
        thucTe = $"Đếm được {soPhim} phim, trên tab ghi {soTrenTab}";

        Assert.That(soPhim, Is.EqualTo(soTrenTab));
    }

    [Test]
    public void LichChieu_ChonNgayThuHai_NgayDoDuocDanhDau()
    {
        var lichChieu = new ShowtimesPage(driver).MoTrang();
        int soNgay = lichChieu.DemSoNgay();
        thucTe = $"Có {soNgay} ngày";
        Assert.That(soNgay, Is.EqualTo(7));

        // Khong viet cung ngay vi lich chieu doi moi ngay
        string ngay = lichChieu.ChonNgay(1);

        string dangChon = lichChieu.LayNgayDangChon();
        thucTe = $"Có {soNgay} ngày\nĐã bấm {ngay}, ngày được đánh dấu: {dangChon}";

        Assert.That(dangChon, Is.EqualTo(ngay));
    }

    [Test]
    public void BapNuoc_LocNhomCombo_ItMonHonVaGiaCoDonViDong()
    {
        var menu = new MenuPage(driver).MoTrang();
        int tatCa = menu.DemMon();

        menu.LocNhomCombo();

        string nhom = menu.LayNhomDangChon();
        int soMon = menu.DemMon();
        var gia = menu.LayDanhSachGia();
        thucTe = $"Nhóm đang chọn: {nhom}\nCòn {soMon}/{tatCa} món, giá: {string.Join("; ", gia)}";

        // Kiem ca 3 dieu kien roi moi bao loi: sai cho nao cung thay het trong mot lan chay
        Assert.Multiple(() =>
        {
            Assert.That(nhom, Is.EqualTo("Combo"));
            Assert.That(soMon, Is.LessThan(tatCa));
            Assert.That(gia, Has.All.EndsWith("₫"));
        });
    }

    private static IEnumerable<TestCaseData> DuLieuNhomMon() =>
        DocJson.DanhSach<NhomMonData>("nhom-mon.json")
            .Select(d => new TestCaseData(d).SetName($"BapNuoc_LocNhom_{d.Ten}").SetDescription(d.GhiChu));

    [TestCaseSource(nameof(DuLieuNhomMon))]
    public void BapNuoc_LocTheoNhom(NhomMonData d)
    {
        var menu = new MenuPage(driver).MoTrang();
        int tatCa = menu.DemMon();

        menu.LocNhom(d.CategoryId);

        string nhom = menu.LayNhomDangChon();
        int soMon = menu.DemMon();
        var gia = menu.LayDanhSachGia();
        thucTe = $"Nhóm đang chọn: {nhom}\nCòn {soMon}/{tatCa} món, giá: {string.Join("; ", gia)}";

        Assert.Multiple(() =>
        {
            Assert.That(nhom, Is.EqualTo(d.TenNhom));
            Assert.That(soMon, Is.LessThan(tatCa));
            Assert.That(gia, Has.All.EndsWith("₫"));
        });
    }
}
