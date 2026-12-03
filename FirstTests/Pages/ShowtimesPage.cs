using FirstTests.Core;
using FirstTests.Utilities;
using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang lich chieu: cac nut chon ngay.</summary>
public class ShowtimesPage : BasePage
{
    private readonly By nutNgay = By.CssSelector(".day-chip");
    private readonly By ngayDangChon = By.CssSelector(".day-chip[aria-current='date']");

    public ShowtimesPage(IWebDriver driver) : base(driver) { }

    public ShowtimesPage MoTrang()
    {
        MoDuongDan("showtimes");
        return this;
    }

    public int DemSoNgay() => TimTatCa(nutNgay).Count;

    /// <summary>Bam nut ngay thu n (tinh tu 0), cho trang moi tai xong, tra ve ngay cua nut do (yyyy-MM-dd).</summary>
    public string ChonNgay(int viTri)
    {
        var nut = TimTatCa(nutNgay)[viTri];
        string ngay = LayNgayTrongLink(nut);
        Log.Info($"Chon ngay {ngay}");
        CheDoXem.TruocKhiThaoTac(driver, nut);
        nut.Click();
        ChoUrlChua($"date={ngay}");
        return ngay;
    }

    public string LayNgayDangChon() => LayNgayTrongLink(Tim(ngayDangChon));

    // href co dang /showtimes?date=2026-12-02&cinemaId=1
    private static string LayNgayTrongLink(IWebElement link)
    {
        string href = link.GetDomAttribute("href") ?? "";
        return href.Split("date=")[1][.."yyyy-MM-dd".Length];
    }
}
