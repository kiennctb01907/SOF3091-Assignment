using System.Globalization;
using System.Net;
using System.Text;
using FirstTests.Config;
using FirstTests.Core;
using OpenQA.Selenium;

namespace FirstTests.Utilities;

/// <summary>
/// Xuat bao cao HTML (mot file, khong can Internet de xem), roi tu file do chup anh PNG va in ra PDF.
/// </summary>
public static class BaoCaoHtml
{
    private const int RongAnh = 1500;
    private const int CaoToiDa = 12000;

    private const string Css = """
        *{box-sizing:border-box}
        body{margin:0;padding:24px;background:#f3f5f8;color:#1f2937;font:14px/1.45 "Segoe UI",Arial,sans-serif}
        h1{margin:0 0 4px;font-size:24px;color:#1F4E79}
        h2{margin:26px 0 8px;font-size:18px;color:#1F4E79}
        .mo-ta{margin:0 0 18px;color:#4b5563}
        .the{display:flex;flex-wrap:wrap;gap:12px}
        .the div{flex:1;min-width:130px;padding:12px 16px;border-radius:6px;background:#fff;border-left:6px solid #2E75B6}
        .the b{display:block;font-size:26px}
        .the .pass{border-color:#3c9a4a}.the .fail{border-color:#d1382c}.the .skip{border-color:#e0a100}
        .thanh{display:flex;height:14px;margin:14px 0 0;border-radius:7px;overflow:hidden;background:#d9dee5}
        .thanh .pass{background:#3c9a4a}.thanh .fail{background:#d1382c}.thanh .skip{background:#e0a100}
        table{width:100%;border-collapse:collapse;background:#fff;table-layout:fixed}
        th,td{padding:7px 9px;border:1px solid #b8c2cf;text-align:left;vertical-align:top;overflow-wrap:anywhere}
        th{background:#2E75B6;color:#fff}
        th.thuc-te{background:#FFC000;color:#3b2f00}
        td{white-space:pre-line}
        .giua{text-align:center}
        tr.pass td{background:#E2EFDA}tr.fail td{background:#F8CBAD}tr.skip td{background:#FFF2CC}
        tr.tong td{background:#DDEBF7;font-weight:bold}
        img{display:block;max-width:100%;margin-top:8px;border:1px solid #8a94a3}
        @media print{
          body{padding:0;background:#fff;font-size:12px;-webkit-print-color-adjust:exact;print-color-adjust:exact}
          td:first-child{overflow-wrap:normal}
          h2{break-after:avoid}
          tr{break-inside:avoid}
          thead{display:table-header-group}
          img{max-height:9cm;width:auto}
        }
        """;

    /// <summary>Ghi file HTML, tra ve duong dan.</summary>
    public static string XuatHtml(string file, List<(string Module, List<DongKetQua> Ca)> nhom)
    {
        var tatCa = nhom.SelectMany(n => n.Ca).ToList();
        int pass = Dem(tatCa, "Pass"), fail = Dem(tatCa, "Fail"), skip = Dem(tatCa, "Skip");

        var h = new StringBuilder();
        h.Append("<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\">")
            .Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
            .Append("<title>Báo cáo kiểm thử FPoly Cinema</title><style>").Append(Css).Append("</style></head><body>")
            .Append("<h1>BÁO CÁO KẾT QUẢ KIỂM THỬ – FPOLY CINEMA</h1>")
            .Append($"<p class=\"mo-ta\">Web kiểm thử: {Ma(ConfigReader.Load().BaseUrl)} | Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>")
            .Append("<div class=\"the\">")
            .Append($"<div>Tổng số ca<b>{tatCa.Count}</b></div>")
            .Append($"<div class=\"pass\">Pass<b>{pass}</b></div>")
            .Append($"<div class=\"fail\">Fail<b>{fail}</b></div>")
            .Append($"<div class=\"skip\">Skip<b>{skip}</b></div>")
            .Append($"<div>Tỷ lệ Pass (không tính Skip)<b>{TyLe(pass, fail)}</b></div></div>")
            .Append($"<div class=\"thanh\">{Doan("pass", pass)}{Doan("fail", fail)}{Doan("skip", skip)}</div>");

        h.Append("<h2>Tổng quan theo module</h2><table><thead><tr><th>Module</th><th class=\"giua\">Tổng</th><th class=\"giua\">Pass</th>")
            .Append("<th class=\"giua\">Fail</th><th class=\"giua\">Skip</th><th class=\"giua\">Tỷ lệ Pass</th></tr></thead><tbody>");
        foreach (var (module, ca) in nhom) DongTong(h, module, ca, "");
        DongTong(h, "TỔNG CỘNG", tatCa, " class=\"tong\"");
        h.Append("</tbody></table>");

        foreach (var (module, ca) in nhom)
        {
            h.Append($"<h2>{Ma(module)}</h2><table><colgroup><col style=\"width:11%\"><col style=\"width:17%\"><col style=\"width:16%\">")
                .Append("<col style=\"width:21%\"><col style=\"width:22%\"><col style=\"width:6%\"><col style=\"width:7%\"></colgroup>")
                .Append("<thead><tr><th>Mã TC</th><th>Tên Test Case</th><th>Dữ liệu đầu vào</th><th>Kết quả mong đợi</th>")
                .Append("<th class=\"thuc-te\">Kết quả thực tế</th><th class=\"giua\">Giây</th><th class=\"giua\">Kết quả</th></tr></thead><tbody>");
            foreach (var d in ca)
            {
                var k = d.KichBan;
                h.Append($"<tr class=\"{Lop(d.KetQua)}\"><td>{Ma(k.MaTC)}</td><td>{Ma(k.TenTC)}</td><td>{Ma(k.DuLieuVao)}</td>")
                    .Append($"<td>{Ma(k.MongDoi)}</td><td>{Ma(d.ThucTe)}{AnhNhung(d.Anh)}</td>")
                    .Append($"<td class=\"giua\">{d.Giay.ToString("0.0", CultureInfo.InvariantCulture)}</td>")
                    .Append($"<td class=\"giua\"><b>{Ma(d.KetQua)}</b></td></tr>");
            }
            h.Append("</tbody></table>");
        }
        h.Append("</body></html>");

        File.WriteAllText(file, h.ToString(), new UTF8Encoding(false));
        return file;
    }

    /// <summary>Mo file HTML bang trinh duyet chay an roi chup toan bo trang thanh anh PNG.</summary>
    public static string XuatPng(string fileHtml, string filePng)
    {
        IWebDriver driver = MoBaoCaoBangTrinhDuyetAn(fileHtml);
        try
        {
            var js = (IJavaScriptExecutor)driver;
            int caoTrang = Convert.ToInt32(js.ExecuteScript("return document.documentElement.scrollHeight;"));
            int khung = Convert.ToInt32(js.ExecuteScript("return window.outerHeight - window.innerHeight;"));
            driver.Manage().Window.Size = new System.Drawing.Size(RongAnh, Math.Min(caoTrang, CaoToiDa) + Math.Max(0, khung));

            ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(filePng);
            if (caoTrang > CaoToiDa) Log.Warn($"Bao cao dai {caoTrang}px, anh PNG chi lay {CaoToiDa}px dau. Xem day du trong file HTML hoac PDF.");
            return filePng;
        }
        finally
        {
            driver.Quit();
            driver.Dispose();
        }
    }

    /// <summary>
    /// In file HTML ra PDF kho A4 nam ngang bang trinh duyet chay an. Khac anh PNG, PDF tu chia trang
    /// nen bao cao dai bao nhieu cung khong bi cat.
    /// </summary>
    public static string XuatPdf(string fileHtml, string filePdf)
    {
        IWebDriver driver = MoBaoCaoBangTrinhDuyetAn(fileHtml);
        try
        {
            var tuyChon = new PrintOptions
            {
                Orientation = PrintOrientation.Landscape,
                PageDimensions = PrintOptions.PageSize.A4,
                OutputBackgroundImages = true,   // giu mau xanh/do cua dong Pass/Fail
                ShrinkToFit = true
            };
            ((ISupportsPrint)driver).Print(tuyChon).SaveAsFile(filePdf);
            return filePdf;
        }
        finally
        {
            driver.Quit();
            driver.Dispose();
        }
    }

    /// <summary>Mo file bao cao bang Chrome chay an (luon an, khong phu thuoc Headless trong appsettings.json).</summary>
    private static IWebDriver MoBaoCaoBangTrinhDuyetAn(string fileHtml)
    {
        var cfg = ConfigReader.Load();
        IWebDriver driver = DriverFactory.Create(new TestConfig
        {
            Browser = cfg.Browser,
            PageLoadSeconds = cfg.PageLoadSeconds,
            Headless = true,
            LoadImages = true,    // de hien anh chup cua ca rot
            WindowWidth = RongAnh,
            WindowHeight = 1000
        });
        try
        {
            driver.Navigate().GoToUrl(new Uri(fileHtml).AbsoluteUri);
            return driver;
        }
        catch
        {
            driver.Quit();
            driver.Dispose();
            throw;
        }
    }

    private static void DongTong(StringBuilder h, string ten, List<DongKetQua> ca, string thuocTinh)
    {
        int pass = Dem(ca, "Pass"), fail = Dem(ca, "Fail");
        h.Append($"<tr{thuocTinh}><td>{Ma(ten)}</td><td class=\"giua\">{ca.Count}</td><td class=\"giua\">{pass}</td>")
            .Append($"<td class=\"giua\">{fail}</td><td class=\"giua\">{Dem(ca, "Skip")}</td><td class=\"giua\">{TyLe(pass, fail)}</td></tr>");
    }

    private static int Dem(List<DongKetQua> ca, string ketQua) => ca.Count(d => d.KetQua == ketQua);

    private static string TyLe(int pass, int fail) =>
        pass + fail == 0 ? "-" : (100.0 * pass / (pass + fail)).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    private static string Doan(string lop, int so) => so == 0 ? "" : $"<span class=\"{lop}\" style=\"flex:{so}\"></span>";

    private static string Lop(string ketQua) => ketQua switch { "Pass" => "pass", "Fail" => "fail", _ => "skip" };

    // Noi dung doc tu web phai ma hoa, neu khong ky tu < > co the lam hong bao cao
    private static string Ma(string s) => WebUtility.HtmlEncode(s);

    // Nhung thang anh vao HTML de chi can gui mot file
    private static string AnhNhung(string? anh) => anh != null && File.Exists(anh)
        ? $"<img alt=\"Ảnh chụp khi ca bị rớt\" src=\"data:image/png;base64,{Convert.ToBase64String(File.ReadAllBytes(anh))}\">"
        : "";
}
