using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages;

/// <summary>Trang mo ra sau khi dang nhap (giong trang inventory cua saucedemo). Moi vai tro co mot trang rieng.</summary>
public class TrangSauDangNhap : BasePage
{
    private readonly By nutDangXuat = By.CssSelector("form[action='/Login/Logout']");

    public TrangSauDangNhap(IWebDriver driver) : base(driver) { }

    /// <summary>Cho toi da 10 giay. Het gio thi khong nem loi, de test ghi lai trang thuc te roi moi so sanh.</summary>
    public TrangSauDangNhap ChoMo(string duongDan)
    {
        try
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(10))
                .Until(_ => DuongDan() == duongDan && TieuDe().Length > 0 && DaDangNhap());
        }
        catch (WebDriverTimeoutException)
        {
            // de cau Assert bao ket qua thuc te
        }
        return this;
    }

    public string DuongDan() => new Uri(driver.Url).AbsolutePath;

    public string TieuDe() => driver.Title;

    /// <summary>Form Dang xuat chi co khi da dang nhap (co the nam trong menu dang dong nen khong xet Displayed).</summary>
    public bool DaDangNhap() => driver.FindElements(nutDangXuat).Count > 0;
}
