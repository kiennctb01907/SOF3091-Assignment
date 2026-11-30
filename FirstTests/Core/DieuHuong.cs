using FirstTests.Utilities;
using OpenQA.Selenium;

namespace FirstTests.Core;

/// <summary>
/// Mo trang. Hosting cua web thinh thoang bi khung khi tra file, nen neu mo qua PageLoadSeconds
/// thi mo lai dung MOT lan va ghi WARN. Chi ap dung cho buoc mo trang, khong chay lai ca test bi rot.
/// </summary>
public static class DieuHuong
{
    public static void Mo(IWebDriver driver, string url)
    {
        try
        {
            driver.Navigate().GoToUrl(url);
        }
        catch (WebDriverTimeoutException)
        {
            Log.Warn($"Mo {url} qua lau, mo lai lan 2");
            driver.Navigate().GoToUrl(url);
        }
    }
}
