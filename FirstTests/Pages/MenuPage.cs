using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang bap nuoc: loc theo nhom va xem gia.</summary>
public class MenuPage : BasePage
{
    private readonly By theMon = By.CssSelector(".combo-card");
    private readonly By giaMon = By.CssSelector(".combo-card .money");
    private readonly By nhomDangChon = By.CssSelector(".filter-chip[aria-current='true']");
    private readonly By nhomCombo = By.CssSelector(".filter-chip[href='/menu?categoryId=4']");

    public MenuPage(IWebDriver driver) : base(driver) { }

    public MenuPage MoTrang()
    {
        MoDuongDan("menu");
        return this;
    }

    public int DemMon() => TimTatCa(theMon).Count;

    public IReadOnlyList<string> LayDanhSachGia() => TimTatCa(giaMon).Select(e => e.Text.Trim()).ToList();

    public MenuPage LocNhomCombo()
    {
        Bam(nhomCombo);
        ChoUrlChua("categoryId=4");
        return this;
    }

    public string LayNhomDangChon() => LayChu(nhomDangChon);
}
