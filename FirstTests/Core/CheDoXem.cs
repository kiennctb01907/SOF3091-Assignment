using FirstTests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace FirstTests.Core;

/// <summary>
/// Che do xem cham de nguoi xem kip theo doi: khoanh do phan tu sap thao tac va dung mot chut.
/// KHONG dung de cho web tai (viec do van do WebDriverWait lam). Bat bang ChamLaiMs trong
/// appsettings.json; ChamLaiMs = 0 hoac trinh duyet chay an (Headless, CI) thi tat.
/// </summary>
public static class CheDoXem
{
    // Luc xem cham chi mo mot trinh duyet moi lan, de cac cua so khong che nhau
    private static readonly SemaphoreSlim luot = new(1, 1);

    public static bool Bat
    {
        get
        {
            var cfg = ConfigReader.Load();
            return cfg.ChamLaiMs > 0 && !cfg.Headless;
        }
    }

    /// <summary>Doi den luot neu dang xem cham. Tra ve true thi phai goi TraLuot() khi xong.</summary>
    public static bool DoiLuot()
    {
        if (!Bat) return false;
        luot.Wait();
        return true;
    }

    public static void TraLuot() => luot.Release();

    /// <summary>
    /// Khoanh do phan tu va dung TRUOC khi thao tac. Khong dung sau khi thao tac, vi nhu vay se che mat
    /// loi thieu cho (ca co y khong cho o Y3 van phai rot).
    /// </summary>
    public static void TruocKhiThaoTac(IWebDriver driver, IWebElement phanTu)
    {
        if (!Bat) return;
        const string js = """
            const e = arguments[0], cu = e.style.outline;
            e.scrollIntoView({block: 'center'});
            e.style.outline = '4px solid red';
            setTimeout(() => { e.style.outline = cu; }, arguments[1]);
            """;
        ((IJavaScriptExecutor)driver).ExecuteScript(js, phanTu, ConfigReader.Load().ChamLaiMs + 300);
        DungLai(driver);
    }

    /// <summary>Dung cuoi ca de xem ket qua. Khong nem loi vi trinh duyet co the da hong.</summary>
    public static void TruocKhiDong(IWebDriver? driver)
    {
        if (!Bat || driver is null) return;
        try
        {
            DungLai(driver);
            DungLai(driver);
        }
        catch (WebDriverException)
        {
            // trinh duyet khong con phan hoi thi dong luon
        }
    }

    private static void DungLai(IWebDriver driver) =>
        new Actions(driver).Pause(TimeSpan.FromMilliseconds(ConfigReader.Load().ChamLaiMs)).Perform();
}
