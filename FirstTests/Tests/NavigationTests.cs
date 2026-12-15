using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Dieu huong: mo thang tung duong dan (Data/trang.json) va bam cac lien ket o dau trang,
/// thanh vi tri trang, cuoi trang (Data/lien-ket.json). Chi xem trang, khong gui du lieu nao.
/// </summary>
[TestFixture, Category("Navigation")]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.Children)]
public class NavigationTests : BaseTest
{
    private static IEnumerable<TestCaseData> DuLieuTrang() =>
        DocJson.DanhSach<TrangData>("trang.json")
            .Select(d => new TestCaseData(d).SetName($"MoTrang_{d.LoaiCa}_{d.Ten}").SetDescription(d.GhiChu));

    private static IEnumerable<TestCaseData> DuLieuLienKet() =>
        DocJson.DanhSach<LienKetData>("lien-ket.json")
            .Select(d => new TestCaseData(d).SetName($"BamLienKet_{d.Ten}").SetDescription(d.GhiChu));

    [TestCaseSource(nameof(DuLieuTrang))]
    public void MoDuongDan_DungTieuDe(TrangData d)
    {
        var trang = new TrangChung(driver).MoTrang(d.DuongDan);

        string tieuDe = trang.TieuDeTab, tieuDeLon = trang.LayTieuDeLon();
        thucTe = $"Tiêu đề: {tieuDe}\nTiêu đề lớn: {tieuDeLon}";

        Assert.Multiple(() =>
        {
            Assert.That(tieuDe, Is.EqualTo(d.TieuDe), d.GhiChu);
            Assert.That(tieuDeLon, Is.EqualTo(d.TieuDeLon), d.GhiChu);
        });
    }

    [TestCaseSource(nameof(DuLieuLienKet))]
    public void BamLienKet_MoDungTrang(LienKetData d)
    {
        var trang = new TrangChung(driver).MoTrang(d.TrangBatDau)
            .BamLienKet(d.Vung, d.Href, d.DuongDanMongDoi);

        thucTe = $"Đang ở {trang.DuongDanHienTai}\nTiêu đề: {trang.TieuDeTab}";

        Assert.Multiple(() =>
        {
            Assert.That(trang.DuongDanHienTai, Is.EqualTo(d.DuongDanMongDoi).IgnoreCase);
            Assert.That(trang.TieuDeTab, Is.EqualTo(d.TieuDe), d.GhiChu);
        });
    }

    [Test]
    public void TrangKhongTonTai_BamVeTrangChinh()
    {
        var trang = new TrangChung(driver).MoTrang("khong-co-trang-nay").BamVeTrangChinh();

        thucTe = $"Đang ở {trang.DuongDanHienTai}\nTiêu đề: {trang.TieuDeTab}";

        Assert.That(trang.TieuDeTab, Is.EqualTo("Trang chủ · FPoly Cinema"));
    }
}
