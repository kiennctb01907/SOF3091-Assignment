using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang chi tiet mot phim.</summary>
public class MovieDetailPage : BasePage
{
    private readonly By tenPhim = By.Id("movie-title");

    public MovieDetailPage(IWebDriver driver) : base(driver) { }

    public string LayTenPhim() => LayChu(tenPhim);
}
