using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang dat ve. Test chi kiem tra trang da mo dung phim, KHONG chon ghe va khong dat ve.</summary>
public class BookingPage : BasePage
{
    public BookingPage(IWebDriver driver) : base(driver) { }

    public string LayTieuDe()
    {
        wait.Until(d => d.Title.StartsWith("Đặt vé"));
        return driver.Title;
    }
}
