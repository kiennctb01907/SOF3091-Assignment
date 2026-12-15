using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang danh sach phim.</summary>
public class MoviesPage : BasePage
{
    private readonly By thePhim = By.CssSelector(".movie-card");
    private readonly By tenPhim = By.CssSelector(".movie-card .title a");
    private readonly By soPhimTrenTab = By.CssSelector("a[aria-current='page'] .count-pill");

    public MoviesPage(IWebDriver driver) : base(driver) { }

    public MoviesPage MoTabDangChieu()
    {
        MoDuongDan("movies?tab=now");
        return this;
    }

    public MoviesPage MoTabSapChieu()
    {
        MoDuongDan("movies?tab=soon");
        Tim(soPhimTrenTab);
        return this;
    }

    /// <summary>Dem phim khi danh sach co the rong (trang do may chu tao san nen khong can cho).</summary>
    public int DemPhimCoTheRong() => driver.FindElements(thePhim).Count;

    public int DemPhim() => TimTatCa(thePhim).Count;

    public int LaySoPhimTrenTab() => int.Parse(LayChu(soPhimTrenTab));

    public string LayTenPhimDauTien() => LayChu(tenPhim);

    public MovieDetailPage MoPhimDauTien()
    {
        Bam(tenPhim);
        ChoUrlChua("/movies/");
        return new MovieDetailPage(driver);
    }
}
