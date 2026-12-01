using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Y3 - So sanh khong cho va co cho. Trong khung "Mua ve nhanh", vua chon phim xong thi o Ngay van
/// bi khoa va hien "Dang tai...", sau do JavaScript moi do danh sach ngay vao.
/// </summary>
[TestFixture, Category("Wait")]
public class WaitTests : BaseTest
{
    /// <summary>
    /// KHONG CHO: dem so ngay NGAY sau khi chon phim. Danh dau [Explicit] de khong lam do bo test;
    /// chay bang: dotnet test --filter "Name=KhongCho_DemNgaySauKhiChonPhim"
    /// </summary>
    [Test, Explicit("Dung de chung minh loi dong bo (Y3). Chay thu cong bang --filter.")]
    public void KhongCho_DemNgaySauKhiChonPhim()
    {
        var home = new HomePage(driver);
        home.ChonPhimDauTien();

        int soNgay = home.DemSoNgayKhongCho();
        thucTe = $"Đếm được {soNgay} ngày";

        Assert.That(soNgay, Is.GreaterThan(0));
    }

    /// <summary>CO CHO: cung buoc tren nhung cho o Ngay co du lieu that roi moi chon.</summary>
    [Test]
    public void CoCho_NgayTaiXong_ChonDuocNgay()
    {
        var home = new HomePage(driver);
        home.ChonPhimDauTien();

        string ngay = home.ChonNgayDauTien();
        thucTe = $"Đã chọn ngày: {ngay}";

        // Muc ngay co dang "T3 01/12", khong viet cung ngay vi lich chieu doi moi ngay
        Assert.That(ngay, Does.Match(@"\d{2}/\d{2}$"));
    }
}
