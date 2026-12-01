using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Y5 - Data-Driven: moi bo trong login-validation.json va register-validation.json la mot ca test.
/// Them ca chi can sua file JSON. Cac ca nay chi xem kiem tra du lieu tren trinh duyet:
/// khong nhap mat khau, khong tao tai khoan, khong gui du lieu len may chu.
/// </summary>
[TestFixture, Category("DataDriven")]
// Moi ca mot doi tuong rieng (driver rieng) nen cac ca trong lop nay cung chay song song duoc
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.Children)]
public class ValidationTests : BaseTest
{
    // Nguon du lieu phai la static vi NUnit goi no truoc khi tao doi tuong cua lop
    private static IEnumerable<TestCaseData> DuLieuDangNhap() =>
        DocJson.DanhSach<LoginValidationData>("login-validation.json")
            .Select(d => new TestCaseData(d).SetName($"DangNhap_{d.LoaiCa}_{d.Ten}").SetDescription(d.GhiChu));

    private static IEnumerable<TestCaseData> DuLieuDangKy() =>
        DocJson.DanhSach<RegisterValidationData>("register-validation.json")
            .Select(d => new TestCaseData(d).SetName($"DangKy_{d.LoaiCa}_{d.Ten}").SetDescription(d.GhiChu));

    [TestCaseSource(nameof(DuLieuDangNhap))]
    public void DangNhap_ThieuMatKhau(LoginValidationData d)
    {
        var loginPage = new LoginPage(driver).MoTrang().BamDangNhapKhiThieuMatKhau(d.Email);

        string loiEmail = loginPage.LayLoiEmail(), loiMatKhau = loginPage.LayLoiMatKhau();
        thucTe = $"Lỗi email: {KichBan.HienLoi(loiEmail)}\nLỗi mật khẩu: {KichBan.HienLoi(loiMatKhau)}";

        Assert.That(loiEmail, Is.EqualTo(d.LoiEmail), d.GhiChu);
        Assert.That(loiMatKhau, Is.EqualTo("Bạn chưa nhập mật khẩu."));
    }

    [TestCaseSource(nameof(DuLieuDangKy))]
    public void DangKy_KiemTraTungO(RegisterValidationData d)
    {
        var registerPage = new RegisterPage(driver).MoTrang().NhapVaRoiO(d.Truong, d.GiaTri);

        string loi = registerPage.LayLoi(d.Truong);
        thucTe = $"Lỗi ô {d.Truong}: {KichBan.HienLoi(loi)}";

        Assert.That(loi, Is.EqualTo(d.ThongBaoLoi), d.GhiChu);
    }
}
