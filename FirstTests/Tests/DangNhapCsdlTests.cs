using FirstTests.Config;
using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Dang nhap bang du lieu trong bang dbo.Account (SQL Server), kiem tra trang mo ra theo vai tro.
/// Tai khoan nay thuoc CSDL test nen CHI chay voi web tren localhost, tro toi web that thi bo qua.
/// </summary>
[TestFixture, Category("CSDL")]
public class DangNhapCsdlTests : BaseTest
{
    // Chi dua ma ca vao tham so, khong dua mat khau, de ten test va file .trx khong lo mat khau
    private static IEnumerable<TestCaseData> MaCaTuBangAccount()
    {
        List<string> ma = new();
        try
        {
            if (ConfigReader.Load().LaWebTrenMay()) ma = AccountDb.DanhSach().Select(a => a.MaTC).ToList();
        }
        catch (Exception)
        {
            // Khong nem loi luc NUnit tim test. Ca TC_AUTH_DB ben duoi se bao loi ket noi.
        }

        if (ma.Count == 0) ma.Add("");
        return ma.Select(m => new TestCaseData(m).SetName($"DangNhapCSDL_{(m.Length == 0 ? "TC_AUTH_DB" : m)}"));
    }

    [TestCaseSource(nameof(MaCaTuBangAccount))]
    public void DangNhap_TuBangAccount(string maTC)
    {
        if (!cfg.LaWebTrenMay())
            Assert.Ignore("Tai khoan trong bang Account chi dung voi web tren localhost. Chay tools/ChayTestLocalhost.ps1.");

        var tk = AccountDb.Lay(maTC);
        var loginPage = new LoginPage(driver).MoTrang().GuiForm(tk.Email, tk.MatKhau);

        if (tk.ThanhCong)
        {
            var trang = new TrangSauDangNhap(driver).ChoMo(tk.TrangMongDoi);
            bool daDangNhap = trang.DaDangNhap();
            thucTe = $"{(daDangNhap ? "Đã đăng nhập" : "Chưa đăng nhập")}, đang ở {trang.DuongDan()}\nTiêu đề: {trang.TieuDe()}";

            Assert.That(daDangNhap, Is.True, "Khong thay form Dang xuat");
            Assert.That(trang.DuongDan(), Is.EqualTo(tk.TrangMongDoi));
            Assert.That(trang.TieuDe(), Is.EqualTo(tk.TieuDeMongDoi));
        }
        else
        {
            string thongBao = loginPage.LayThongBao();
            bool conForm = loginPage.CoFormDangNhap();
            thucTe = $"{(conForm ? "Ở lại trang đăng nhập" : $"Đang ở {loginPage.UrlHienTai}")}\nThông báo: {KichBan.HienLoi(thongBao)}";

            Assert.That(conForm, Is.True);
            Assert.That(thongBao, Does.Contain(tk.ThongBaoMongDoi));
        }
    }
}
