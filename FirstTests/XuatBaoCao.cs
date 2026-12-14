using System.Diagnostics;
using FirstTests.Config;
using FirstTests.Utilities;

namespace FirstTests;

/// <summary>
/// NUnit tu goi ham nay MOT lan sau khi tat ca test chay xong (ke ca khi co ca rot), nen chay bang
/// dotnet test hay Test Explorer deu tu xuat 4 file cung ten trong TestResults: Excel, HTML, PNG va PDF.
/// </summary>
[SetUpFixture]
public class XuatBaoCao
{
    [OneTimeTearDown]
    public void XuatTatCa()
    {
        var nhom = KetQuaTest.TheoModule();
        if (nhom.Count == 0) return;

        string ten = Path.Combine(KetQuaTest.ThuMucBaoCao(), $"KET_QUA_KIEM_THU_{DateTime.Now:yyyyMMdd_HHmmss}");
        var loi = new List<Exception>();

        // Moi loai xuat rieng: loai nay loi thi cac loai sau van duoc tao
        Thu("EXCEL", () => BaoCaoExcel.Xuat(ten + ".xlsx", nhom), loi);
        string? html = Thu("HTML", () => BaoCaoHtml.XuatHtml(ten + ".html", nhom), loi);
        if (html != null)
        {
            Thu("ANH PNG", () => BaoCaoHtml.XuatPng(html, ten + ".png"), loi);
            Thu("PDF", () => BaoCaoHtml.XuatPdf(html, ten + ".pdf"), loi);
            MoBaoCao(html);
        }

        // Bao loi sau cung, khong am tham bo qua khi thieu file
        if (loi.Count > 0) throw new AggregateException("Co bao cao khong xuat duoc.", loi);
    }

    private static string? Thu(string loai, Func<string> xuat, List<Exception> loi)
    {
        try
        {
            string file = xuat();
            TestContext.Progress.WriteLine($"DA XUAT BAO CAO {loai}: {file}");
            return file;
        }
        catch (Exception e)
        {
            TestContext.Progress.WriteLine($"KHONG XUAT DUOC BAO CAO {loai}: {e.Message}");
            loi.Add(e);
            return null;
        }
    }

    /// <summary>Mo bao cao bang trinh duyet mac dinh. Khong mo duoc thi bo qua vi file da co san.</summary>
    private static void MoBaoCao(string file)
    {
        bool laCI = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));
        if (!ConfigReader.Load().MoBaoCao || laCI || !OperatingSystem.IsWindows()) return;
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception e)
        {
            TestContext.Progress.WriteLine($"Khong tu mo duoc bao cao: {e.Message}");
        }
    }
}
