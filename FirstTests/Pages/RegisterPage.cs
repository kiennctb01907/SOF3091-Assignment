using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>
/// Trang dang ky. Page nay chi nhap roi roi khoi o de xem thong bao kiem tra du lieu ngay tren trinh duyet.
/// Co y KHONG co ham bam "Tao tai khoan" de test khong tao tai khoan rac tren web that.
/// </summary>
public class RegisterPage : BasePage
{
    private readonly By formDangKy = By.CssSelector("form[action='/Login/Register']");

    public RegisterPage(IWebDriver driver) : base(driver) { }

    // Cac o tren form dang ky deu co id trung ten truong (FullName, Email, Phone)
    private static By ONhap(string tenTruong) => By.Id(tenTruong);
    private static By LoiCua(string tenTruong) => By.CssSelector($"[data-valmsg-for='{tenTruong}']");

    public RegisterPage MoTrang()
    {
        MoDuongDan("Login/Register");
        Tim(ONhap("FullName"));
        ChoGanKiemTraForm(formDangKy);
        return this;
    }

    /// <summary>Nhap vao 1 o, bam Tab de roi o va cho trang kiem tra xong o do.</summary>
    public RegisterPage NhapVaRoiO(string tenTruong, string giaTri)
    {
        Nhap(ONhap(tenTruong), giaTri);
        Tim(ONhap(tenTruong)).SendKeys(Keys.Tab);
        ChoKiemTraXong(ONhap(tenTruong));
        return this;
    }

    public string LayLoi(string tenTruong) => driver.FindElement(LoiCua(tenTruong)).Text.Trim();
}
