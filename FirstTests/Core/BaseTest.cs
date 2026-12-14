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
    private bool dangGiuLuot;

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
        dangGiuLuot = CheDoXem.DoiLuot();
        dongHo.Restart();   // khong tinh thoi gian doi den luot
        Log.Info($"BAT DAU - trinh duyet {cfg.Browser}, headless={cfg.Headless}");

        driver = DriverFactory.Create(cfg);
        DieuHuong.Mo(driver, cfg.BaseUrl);
        Log.Info($"Da mo {cfg.BaseUrl}");
    }

    [TearDown]
    public void DongDriver()
    {
        var ketQua = TestContext.CurrentContext.Result;
        string? anh = null;
        try
        {
            if (ketQua.Outcome.Status == TestStatus.Failed)
            {
                Log.Error($"ROT sau {dongHo.Elapsed.TotalSeconds:0.0}s: {ketQua.Message?.Split('\n')[0].Trim()}");
                anh = ScreenshotHelper.Chup(driver);
                if (anh != null) Log.Error($"Da chup man hinh: {anh}");
            }
            else
            {
                Log.Info($"OK - xong sau {dongHo.Elapsed.TotalSeconds:0.0}s");
            }
        }
        finally
        {
            // Chup anh hay ghi bao cao loi cung khong duoc de trinh duyet bi bo lai chay ngam
            try
            {
                GhiVaoBaoCao(ketQua, anh);
            }
            finally
            {
                try
                {
                    CheDoXem.TruocKhiDong(driver);
                    driver?.Quit();
                    driver?.Dispose();
                }
                finally
                {
                    // Luon tra luot, neu khong cac ca sau se doi mai
                    if (dangGiuLuot) CheDoXem.TraLuot();
                    dangGiuLuot = false;
                }
            }
        }
    }

    /// <summary>
    /// Ghi dieu doc duoc tren web va ket luan doi chieu voi ket qua mong doi. Phan so sanh cua NUnit
    /// (Expected, But was) khong dua vao bao cao, muon xem thi mo Test Explorer hoac file .trx.
    /// </summary>
    private void GhiVaoBaoCao(TestContext.ResultAdapter ketQua, string? anh)
    {
        string loi = ketQua.Message?.Trim() ?? "";
        void Them(string noiDung, string pass) =>
            KetQuaTest.Them(new DongKetQua(kichBan, noiDung, pass, dongHo.Elapsed.TotalSeconds, anh));

        switch (ketQua.Outcome.Status)
        {
            case TestStatus.Failed:
                // Label "Error": test dung giua chung vi ngoai le, chua toi cau Assert nen chua doi chieu duoc
                string ketLuan = ketQua.Outcome.Label == ResultState.Error.Label
                    ? $"Chưa đối chiếu được: {LyDoDung(loi)}"
                    : "Đối chiếu: Không khớp kết quả mong đợi";
                Them($"{DaDoc()}\n{ketLuan}", "Fail");
                break;
            case TestStatus.Skipped:
            case TestStatus.Inconclusive:
                Them($"Không chạy: {loi}", "Skip");
                break;
            default:
                Them($"{DaDoc()}\nĐối chiếu: Khớp kết quả mong đợi", "Pass");
                break;
        }
    }

    private string DaDoc() => thucTe.Length > 0 ? thucTe : TrangHienTai();

    /// <summary>Rut gon thong bao ngoai le, dang "Ten.Ngoai.Le : noi dung", thanh mot dong de doc.</summary>
    private static string LyDoDung(string loi)
    {
        if (loi.Contains(nameof(WebDriverTimeoutException))) return "hết thời gian chờ, web không hiện nội dung cần kiểm tra";
        string dongDau = loi.Split('\n')[0].Trim();
        int i = dongDau.IndexOf(" : ", StringComparison.Ordinal);
        return i < 0 ? dongDau : dongDau[(i + 3)..];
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
