using FirstTests.Core;
using FirstTests.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages;

/// <summary>
/// Trang chu. Khung "Mua ve nhanh" tai danh sach phim, ngay, suat bang JavaScript:
/// chon xong o truoc thi o sau moi co du lieu va moi het bi khoa.
/// </summary>
public class HomePage : BasePage
{
    private readonly By oPhim = By.Id("qb-movie");
    private readonly By oNgay = By.Id("qb-date");
    private readonly By oSuat = By.Id("qb-time");
    private readonly By mucNgay = By.CssSelector("#qb-date option:not([value=''])");
    private readonly By nutMuaVe = By.CssSelector("[data-qb='go']");
    private readonly By linkDangNhap = By.CssSelector("header a[href^='/Login/Login']");

    public HomePage(IWebDriver driver) : base(driver) { }

    public LoginPage MoTrangDangNhap()
    {
        Bam(linkDangNhap);
        ChoUrlChua("/Login/Login");
        return new LoginPage(driver);
    }

    /// <summary>Chon phim dau tien trong danh sach, tra ve ten phim.</summary>
    public string ChonPhimDauTien() => ChonMucDauTien(oPhim);

    public string ChonNgayDauTien() => ChonMucDauTien(oNgay);

    public string ChonSuatDauTien() => ChonMucDauTien(oSuat);

    public bool NutMuaVeBamDuoc() => Tim(nutMuaVe).Enabled;

    public HomePage ChoNutMuaVeSang()
    {
        wait.Until(d => d.FindElement(nutMuaVe).Enabled);
        return this;
    }

    /// <summary>Bam Mua ve: chi mo trang dat ve, khong chon ghe.</summary>
    public BookingPage BamMuaVe()
    {
        Bam(nutMuaVe);
        ChoUrlChua("/booking");
        return new BookingPage(driver);
    }

    /// <summary>Doi sang phim thu hai, cho den khi nut Mua ve bi khoa lai.</summary>
    public HomePage ChonPhimThuHai()
    {
        ChonMuc(oPhim, 1);
        wait.Until(d => !d.FindElement(nutMuaVe).Enabled);
        return this;
    }

    public bool OSuatBiKhoa() => !Tim(oSuat).Enabled;

    /// <summary>Dem so ngay trong o Ngay ma KHONG cho - chi dung de chung minh loi dong bo.</summary>
    public int DemSoNgayKhongCho() => driver.FindElements(mucNgay).Count;

    private string ChonMucDauTien(By oChon) => ChonMuc(oChon, 0);

    /// <summary>Cho o het khoa va co du muc that (khac "Dang tai..."), roi chon muc o vi tri do (tinh tu 0).</summary>
    private string ChonMuc(By oChon, int viTri)
    {
        string giaTri = wait.Until(d =>
        {
            var o = d.FindElement(oChon);
            if (!o.Enabled) return null;
            return o.FindElements(By.TagName("option"))
                .Select(x => x.GetDomAttribute("value"))
                .Where(v => !string.IsNullOrEmpty(v))
                .ElementAtOrDefault(viTri);
        })!;

        Log.Info($"Chon {oChon} = {giaTri}");
        var oChonDuoc = Tim(oChon);
        CheDoXem.TruocKhiThaoTac(driver, oChonDuoc);
        var chon = new SelectElement(oChonDuoc);
        chon.SelectByValue(giaTri);
        return chon.SelectedOption.Text.Trim();
    }
}
