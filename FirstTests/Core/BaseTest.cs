using System.Diagnostics;
using FirstTests.Config;
using FirstTests.Data;
using FirstTests.Utilities;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace FirstTests.Core;

/// <summary>
/// Lop cha cua moi lop test: doc cau hinh, tao trinh duyet, mo trang chu, ghi log va dong trinh duyet.
/// Cac file test KHONG tu viet [SetUp]/[TearDown], new ChromeDriver() hay tu ghi log.
/// driver la field thuong (khong static) nen moi lop test chay song song co trinh duyet rieng.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver driver = null!;
    protected TestConfig cfg = null!;
    private Stopwatch dongHo = null!;
    private KichBan kichBan = new();

    /// <summary>Dieu test doc duoc tren web, gan truoc cau Assert (cot "Ket qua thuc te" trong Excel).</summary>
    protected string thucTe = "";

    [SetUp]
    public void KhoiTaoDriver()
    {
        dongHo = Stopwatch.StartNew();
        thucTe = "";
        var test = TestContext.CurrentContext.Test;
        kichBan = KichBan.Lay(test.Name, test.MethodName, test.Arguments);
        cfg = ConfigReader.Load();
        Log.Info($"BAT DAU - trinh duyet {cfg.Browser}, headless={cfg.Headless}");

        driver = DriverFactory.Create(cfg);
        DieuHuong.Mo(driver, cfg.BaseUrl);
        Log.Info($"Da mo {cfg.BaseUrl}");
    }

    [TearDown]
    public void DongDriver()
    {
        var ketQua = TestContext.CurrentContext.Result;
        try
        {
            GhiVaoBaoCao(ketQua);
            if (ketQua.Outcome.Status == TestStatus.Failed)
            {
                Log.Error($"ROT sau {dongHo.Elapsed.TotalSeconds:0.0}s: {ketQua.Message?.Split('\n')[0].Trim()}");
                string? anh = ScreenshotHelper.Chup(driver);
                if (anh != null) Log.Error($"Da chup man hinh: {anh}");
            }
            else
            {
                Log.Info($"OK - xong sau {dongHo.Elapsed.TotalSeconds:0.0}s");
            }
        }
        finally
        {
            // Chup anh loi khong duoc lam cho trinh duyet bi bo lai chay ngam
            driver?.Quit();
            driver?.Dispose();
        }
    }

    private void GhiVaoBaoCao(TestContext.ResultAdapter ketQua)
    {
        string loi = ketQua.Message?.Trim() ?? "";
        switch (ketQua.Outcome.Status)
        {
            case TestStatus.Failed:
                string daDoc = thucTe.Length > 0 ? thucTe : TrangHienTai();
                BaoCaoExcel.Them(kichBan, $"{daDoc}\nLỗi: {loi}", "Fail");
                break;
            case TestStatus.Skipped:
            case TestStatus.Inconclusive:
                BaoCaoExcel.Them(kichBan, $"Không chạy: {loi}", "Skip");
                break;
            default:
                BaoCaoExcel.Them(kichBan, thucTe.Length > 0 ? thucTe : TrangHienTai(), "Pass");
                break;
        }
    }

    private string TrangHienTai()
    {
        try
        {
            return driver is null ? "Không mở được trình duyệt" : $"Đang ở {new Uri(driver.Url).AbsolutePath}, tiêu đề: {driver.Title}";
        }
        catch (Exception e) when (e is WebDriverException or UriFormatException)
        {
            return "Không đọc được trang hiện tại";
        }
    }
}
