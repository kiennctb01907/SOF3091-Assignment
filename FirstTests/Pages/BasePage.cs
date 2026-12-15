using FirstTests.Config;
using FirstTests.Core;
using FirstTests.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages;

/// <summary>
/// Lop co so cho moi Page: giu driver + WebDriverWait va cung cap ham Tim(By) co CHO TUONG MINH.
/// Cac Page con KHONG tu khai bao lai driver / wait. Thoi gian cho lay tu appsettings.json.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver driver;
    protected readonly WebDriverWait wait;
    protected readonly TestConfig cfg = ConfigReader.Load();

    protected BasePage(IWebDriver driver, int? timeoutGiay = null)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutGiay ?? cfg.TimeoutSeconds));
    }

    /// <summary>Tim phan tu KEM cho: doi den khi phan tu ton tai va hien thi.</summary>
    protected IWebElement Tim(By locator) =>
        wait.Until(d =>
        {
            var e = d.FindElement(locator);
            return e.Displayed ? e : null;
        })!;

    /// <summary>Tim nhieu phan tu: doi den khi co it nhat 1 phan tu.</summary>
    protected IReadOnlyList<IWebElement> TimTatCa(By locator) =>
        wait.Until(d =>
        {
            var list = d.FindElements(locator);
            return list.Count > 0 ? list : null;
        })!;

    protected void Nhap(By locator, string text)
    {
        Log.Info($"Nhap vao {locator}");
        var e = Tim(locator);
        CheDoXem.TruocKhiThaoTac(driver, e);
        e.Clear();
        if (CheDoXem.Bat)
            foreach (char c in text) e.SendKeys(c.ToString());   // go tung ky tu de kip nhin
        else
            e.SendKeys(text);
    }

    /// <summary>
    /// Bam vao phan tu: cuon phan tu ra giua man hinh roi click; neu bi che (quang cao, banner...)
    /// thi cho va thu lai den khi het timeout.
    /// </summary>
    protected void Bam(By locator)
    {
        Log.Info($"Bam {locator}");
        if (CheDoXem.Bat) CheDoXem.TruocKhiThaoTac(driver, Tim(locator));
        wait.Until(d =>
        {
            try
            {
                var e = Tim(locator);
                // Web dat scroll-behavior: smooth. Cuon tu tu thi click luc trang chua cuon toi,
                // nen phai cuon ngay lap tuc (behavior 'instant')
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", e);
                e.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
        });
    }

    protected string LayChu(By locator) => Tim(locator).Text;

    /// <summary>Cho URL chua mot doan chuoi (trang chuyen buoc).</summary>
    protected void ChoUrlChua(string phanUrl) => wait.Until(d => d.Url.Contains(phanUrl));

    /// <summary>Mo mot duong dan ben trong web (BaseUrl lay tu appsettings.json).</summary>
    protected void MoDuongDan(string duongDan)
    {
        string url = $"{cfg.BaseUrl.TrimEnd('/')}/{duongDan}";
        Log.Info($"Mo {url}");
        DieuHuong.Mo(driver, url);
    }

    /// <summary>
    /// Cho jquery-validate gan vao form. Phai cho buoc nay truoc khi bam nut gui, neu khong form
    /// thieu du lieu co the bi gui len may chu thay vi bi chan tren trinh duyet.
    /// </summary>
    protected void ChoGanKiemTraForm(By form) =>
        wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
            "return !!(window.jQuery && jQuery(arguments[0]).data('validator'));", d.FindElement(form))!);

    /// <summary>
    /// Cho trang kiem tra xong mot o SAU KHI ROI O DO (jquery-validate dat aria-invalid la true hoac false).
    /// Khong dung cho luc bam nut gui form, vi khi do aria-invalid khong duoc dat.
    /// </summary>
    protected void ChoKiemTraXong(By oNhap) =>
        wait.Until(d => d.FindElement(oNhap).GetDomAttribute("aria-invalid") is "true" or "false");

    /// <summary>Phan tu cu da mat khoi trang chua (dung de biet trang moi da thay trang cu).</summary>
    protected static bool DaBiThay(IWebElement phanTuCu)
    {
        try
        {
            _ = phanTuCu.Enabled;
            return false;
        }
        catch (WebDriverException e) when (LaPhanTuCu(e))
        {
            return true;
        }
    }

    /// <summary>
    /// Loi nay co phai do trang cu da bi thay khong. Dung luc chuyen trang, Chrome co khi bao
    /// "does not belong to the document" thay cho StaleElementReferenceException. Cac loi khac khong duoc bo qua.
    /// </summary>
    protected static bool LaPhanTuCu(WebDriverException e) =>
        e is StaleElementReferenceException
        || (e is UnknownErrorException && e.Message.Contains("does not belong to the document"));

    public string UrlHienTai => driver.Url;
}
