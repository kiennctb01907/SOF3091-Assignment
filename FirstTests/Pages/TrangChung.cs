using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>
/// Phan dung chung cua moi trang: tieu de lon (h1), menu dau trang, thanh vi tri trang, cuoi trang
/// va trang bao khong tim thay. Locator chi khai bao o day.
/// </summary>
public class TrangChung : BasePage
{
    private readonly By tieuDeLon = By.TagName("h1");
    private readonly By nutVeTrangChinh = By.CssSelector("main a[href='/']");

    public TrangChung(IWebDriver driver) : base(driver) { }

    /// <summary>Mo duong dan ben trong web, rong = trang chu.</summary>
    public TrangChung MoTrang(string duongDan)
    {
        MoDuongDan(duongDan);
        Tim(tieuDeLon);
        return this;
    }

    public string LayTieuDeLon() => LayChu(tieuDeLon).Trim();

    public string TieuDeTab => driver.Title;

    public string DuongDanHienTai => new Uri(driver.Url).AbsolutePath;

    /// <summary>Bam lien ket co href trong mot vung cua trang, cho den khi da sang duong dan mong doi.</summary>
    public TrangChung BamLienKet(string vung, string href, string duongDanMongDoi)
    {
        Bam(LienKetTrong(vung, href));
        ChoDenDuongDan(duongDanMongDoi);
        return this;
    }

    /// <summary>Tren trang bao khong tim thay: bam "Ve trang chinh".</summary>
    public TrangChung BamVeTrangChinh()
    {
        Bam(nutVeTrangChinh);
        ChoDenDuongDan("/");
        return this;
    }

    private void ChoDenDuongDan(string duongDan) =>
        wait.Until(d => new Uri(d.Url).AbsolutePath.Equals(duongDan, StringComparison.OrdinalIgnoreCase));

    private static By LienKetTrong(string vung, string href)
    {
        string khung = vung switch
        {
            "header" => "header",
            "footer" => "footer",
            "duong-dan" => "nav[aria-label='Vị trí trang']",
            _ => throw new ArgumentException($"Khong biet vung '{vung}'")
        };
        return By.CssSelector($"{khung} a[href='{href}']");
    }
}
