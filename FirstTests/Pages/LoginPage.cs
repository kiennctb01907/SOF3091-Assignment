using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang dang nhap FPoly Cinema. Locator chi nam o day (private readonly By).</summary>
public class LoginPage : BasePage
{
    // ===== Locator: day la NOI DUY NHAT khai bao locator cua trang dang nhap =====
    private readonly By formDangNhap = By.CssSelector("form[action='/Login/Login']");
    private readonly By oEmail = By.Id("Email");
    private readonly By oMatKhau = By.Id("Password");
    private readonly By nutDangNhap = By.CssSelector("form[action='/Login/Login'] button[type='submit']");
    private readonly By loiEmail = By.CssSelector("[data-valmsg-for='Email']");
    private readonly By thongBaoChung = By.CssSelector(".auth-form [role='alert']");
    private readonly By loiMatKhau = By.CssSelector("[data-valmsg-for='Password']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public LoginPage MoTrang()
    {
        MoDuongDan("Login/Login");
        Tim(nutDangNhap);
        ChoGanKiemTraForm(formDangNhap);
        return this;
    }

    /// <summary>
    /// Chi nhap email, bo trong mat khau roi bam Dang nhap. Trinh duyet chan ngay nen form khong gui
    /// len may chu. Khi bam nut, trang kiem tra ca form cung luc va KHONG dat aria-invalid (chi dat khi
    /// roi tung o), nen phai cho thong bao o mat khau; luc do thong bao cua email cung da co.
    /// </summary>
    public LoginPage BamDangNhapKhiThieuMatKhau(string email)
    {
        Nhap(oEmail, email);
        Bam(nutDangNhap);
        wait.Until(d => d.FindElement(loiMatKhau).Text.Trim().Length > 0);
        return this;
    }

    /// <summary>Dang nhap day du. Dung hay sai thi trang cung tai lai, nen cho trang cu bi thay.</summary>
    public LoginPage DangNhap(string email, string matKhau)
    {
        Nhap(oEmail, email);
        Nhap(oMatKhau, matKhau);
        var nutCu = Tim(nutDangNhap);
        Bam(nutDangNhap);
        wait.Until(_ => DaBiThay(nutCu));
        return this;
    }

    /// <summary>
    /// Nhap roi bam Dang nhap, dung duoc ca khi de trong. Cho mot trong hai: trang moi thay trang cu,
    /// hoac trinh duyet bao loi ngay tren form.
    /// </summary>
    public LoginPage GuiForm(string email, string matKhau)
    {
        Nhap(oEmail, email);
        Nhap(oMatKhau, matKhau);
        var nutCu = Tim(nutDangNhap);
        Bam(nutDangNhap);
        wait.Until(_ => DaBiThay(nutCu) || LoiTrenForm().Length > 0);
        return this;
    }

    /// <summary>Thong bao khi dang nhap khong duoc: loi chung tu may chu hoac loi o tung o.</summary>
    public string LayThongBao() => wait.Until(_ =>
    {
        string tb = LoiTrenForm();
        return tb.Length > 0 ? tb : null;
    })!;

    private string LoiTrenForm()
    {
        try
        {
            var cacDong = new[] { thongBaoChung, loiEmail, loiMatKhau }
                .SelectMany(l => driver.FindElements(l)).Select(e => e.Text.Trim()).Where(t => t.Length > 0);
            return string.Join(" ", cacDong);
        }
        catch (WebDriverException e) when (LaPhanTuCu(e))
        {
            return "";   // trang dang duoc thay, lan sau doc lai
        }
    }

    /// <summary>Co form dang nhap tren trang khong (khong cho, khong nem loi).</summary>
    public bool CoFormDangNhap() => driver.FindElements(nutDangNhap).Any(e => e.Displayed);

    public string LayLoiEmail() => driver.FindElement(loiEmail).Text.Trim();

    public string LayLoiMatKhau() => driver.FindElement(loiMatKhau).Text.Trim();
}
