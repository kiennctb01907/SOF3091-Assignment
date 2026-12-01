using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Y2 - Dang nhap. Hai ca gui form dang nhap can tai khoan test, doc tu bien moi truong
/// TEST_LoginEmail va TEST_LoginPassword; chua dat thi bo qua. Khong ghi tai khoan vao code hay JSON.
/// </summary>
[TestFixture, Category("Login")]
public class LoginTests : BaseTest
{
    [Test, Category("Smoke")]
    public void BamDangNhapTrenTrangChu_MoTrangDangNhap()
    {
        var loginPage = new HomePage(driver).MoTrangDangNhap();

        bool coForm = loginPage.CoFormDangNhap();
        thucTe = $"{(coForm ? "Có" : "Không có")} form đăng nhập\nTiêu đề: {driver.Title}";

        Assert.That(coForm, Is.True);
        Assert.That(driver.Title, Is.EqualTo("Đăng nhập · FPoly Cinema"));
    }

    [Test, Category("CanTaiKhoan")]
    public void DangNhapHopLe_RoiKhoiTrangDangNhap()
    {
        BoQuaNeuChuaCoTaiKhoan();

        var loginPage = new LoginPage(driver).MoTrang().DangNhap(cfg.LoginEmail, cfg.LoginPassword);

        bool conForm = loginPage.CoFormDangNhap();
        thucTe = conForm ? "Vẫn ở trang đăng nhập" : $"Đã rời trang đăng nhập, đang ở {new Uri(driver.Url).AbsolutePath}";

        Assert.That(conForm, Is.False, "Dang nhap dung thi khong con form dang nhap");
        Assert.That(loginPage.UrlHienTai, Does.Not.Contain("/Login/Login"));
    }

    [Test, Category("CanTaiKhoan")]
    public void DangNhapTaiKhoanKhongTonTai_VanOTrangDangNhap()
    {
        BoQuaNeuChuaCoTaiKhoan();

        // Email va mat khau ngau nhien nen khong dung vao tai khoan cua ai
        string ngauNhien = Guid.NewGuid().ToString("N");
        var loginPage = new LoginPage(driver).MoTrang().DangNhap($"{ngauNhien}@example.com", ngauNhien);

        bool conForm = loginPage.CoFormDangNhap();
        thucTe = conForm ? "Ở lại trang đăng nhập" : $"Đang ở {new Uri(driver.Url).AbsolutePath}";

        Assert.That(conForm, Is.True);
    }

    private void BoQuaNeuChuaCoTaiKhoan()
    {
        if (!cfg.CoTaiKhoanTest())
            Assert.Ignore("Chua dat TEST_LoginEmail va TEST_LoginPassword nen bo qua ca nay.");
    }
}
