using System.Collections.Concurrent;
using ClosedXML.Excel;
using FirstTests.Config;
using FirstTests.Data;

namespace FirstTests.Utilities;

/// <summary>
/// dataOutput: gom ket qua tung ca (BaseTest goi Them) roi xuat file Excel khi chay xong (XuatBaoCao goi Xuat).
/// Moi module mot sheet, gom STT va 11 cot; sheet TONG QUAN dem ket qua bang cong thuc.
/// </summary>
public static class BaoCaoExcel
{
    private sealed record Dong(KichBan KichBan, string ThucTe, string KetQua);

    // Nhieu test ghi cung luc khi chay song song
    private static readonly ConcurrentBag<Dong> danhSach = new();

    private static readonly string[] thuTuModule =
        { "Xác thực", "Đăng ký", "Mua vé nhanh", "Phim và lịch chiếu", "Bắp nước", "Trang chủ" };

    private static readonly (string Ten, double Rong)[] cot =
    {
        ("STT", 6), ("Module", 16), ("Mã TC", 18), ("Tên Test Case", 38), ("Điều kiện tiên quyết", 28),
        ("Bước thực hiện", 36), ("Dữ liệu đầu vào", 32), ("Kết quả mong đợi", 38), ("Kết quả thực tế", 42),
        ("Loại", 13), ("Ưu tiên", 12), ("Kết quả", 10)
    };

    private const int CotKetQua = 12;
    private static readonly XLColor xanhDam = XLColor.FromHtml("#1F4E79");
    private static readonly XLColor xanh = XLColor.FromHtml("#2E75B6");
    private static readonly XLColor vang = XLColor.FromHtml("#FFC000");

    public static void Them(KichBan kichBan, string thucTe, string ketQua) =>
        danhSach.Add(new Dong(kichBan, thucTe, ketQua));

    /// <summary>Xuat file moi cho moi lan chay, tra ve duong dan (null neu khong co ca nao).</summary>
    public static string? Xuat()
    {
        if (danhSach.IsEmpty) return null;

        using var wb = new XLWorkbook();
        wb.Style.Font.FontName = "Calibri";
        wb.Style.Font.FontSize = 10;

        var tongQuan = wb.AddWorksheet("TỔNG QUAN");
        var cacSheet = new List<(string Module, string Sheet, int DongCuoi)>();
        var nhom = danhSach.GroupBy(d => d.KichBan.Module)
            .OrderBy(g => { int i = Array.IndexOf(thuTuModule, g.Key); return i < 0 ? int.MaxValue : i; })
            .ThenBy(g => g.Key);

        int so = 1;
        foreach (var g in nhom)
        {
            string tenSheet = $"{so++:00}_{TenSheet(g.Key)}";
            int dongCuoi = GhiModule(wb.AddWorksheet(tenSheet), tenSheet, g.OrderBy(d => d.KichBan.MaTC, StringComparer.Ordinal).ToList());
            cacSheet.Add((g.Key, tenSheet, dongCuoi));
        }
        GhiTongQuan(tongQuan, cacSheet);

        string thuMuc = Path.Combine(ThuMucGoc(), "TestResults");
        Directory.CreateDirectory(thuMuc);
        string file = Path.Combine(thuMuc, $"KET_QUA_KIEM_THU_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        wb.SaveAs(file, new SaveOptions { EvaluateFormulasBeforeSaving = true });
        return file;
    }

    private static int GhiModule(IXLWorksheet ws, string tenSheet, List<Dong> ds)
    {
        TieuDe(ws, $"KẾT QUẢ KIỂM THỬ – {tenSheet}", cot.Length);
        for (int c = 0; c < cot.Length; c++)
        {
            ws.Cell(2, c + 1).Value = cot[c].Ten;
            ws.Column(c + 1).Width = cot[c].Rong;
        }
        DauBang(ws.Range(2, 1, 2, cot.Length));
        ws.Cell(2, 9).Style.Fill.BackgroundColor = vang;   // cot Ket qua thuc te

        int dong = 3;
        for (int i = 0; i < ds.Count; i++, dong++)
        {
            var k = ds[i].KichBan;
            ws.Cell(dong, 1).Value = i + 1;
            string[] giaTri =
            {
                k.Module, k.MaTC, k.TenTC, k.DieuKien, k.BuocThucHien, k.DuLieuVao,
                k.MongDoi, ds[i].ThucTe, k.Loai, k.UuTien, ds[i].KetQua
            };
            // Gan kieu string nen Excel khong hieu nham thanh cong thuc
            for (int c = 0; c < giaTri.Length; c++) ws.Cell(dong, c + 2).Value = CatNgan(giaTri[c]);

            ws.Range(dong, 1, dong, cot.Length).Style.Fill.BackgroundColor = Mau(ds[i].KetQua);
            ws.Row(dong).Height = Math.Max(45, Enumerable.Range(0, giaTri.Length)
                .Max(c => SoDong(CatNgan(giaTri[c]), cot[c + 1].Rong)) * 14 + 6);
        }

        int dongCuoi = dong - 1;
        var bang = ws.Range(3, 1, dongCuoi, cot.Length);
        bang.Style.Alignment.SetWrapText(true).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        KeVien(bang);
        foreach (int c in new[] { 1, 10, 11, CotKetQua })
            ws.Range(3, c, dongCuoi, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range(2, 1, dongCuoi, cot.Length).SetAutoFilter();
        ws.SheetView.FreezeRows(2);
        TrangIn(ws);
        return dongCuoi;
    }

    private static void GhiTongQuan(IXLWorksheet ws, List<(string Module, string Sheet, int DongCuoi)> cacSheet)
    {
        TieuDe(ws, "TỔNG QUAN KẾT QUẢ KIỂM THỬ – FPOLY CINEMA", 8);
        ws.Cell(2, 1).Value = "Web kiểm thử";
        ws.Cell(2, 3).Value = ConfigReader.Load().BaseUrl;
        ws.Cell(3, 1).Value = "Thời gian xuất";
        ws.Cell(3, 3).Value = DateTime.Now;
        ws.Cell(3, 3).Style.DateFormat.Format = "dd/MM/yyyy HH:mm:ss";
        ws.Cell(3, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

        string[] dau = { "STT", "Module", "Sheet", "Tổng", "Pass", "Fail", "Skip", "Tỷ lệ Pass" };
        for (int c = 0; c < dau.Length; c++) ws.Cell(5, c + 1).Value = dau[c];
        DauBang(ws.Range(5, 1, 5, dau.Length));

        int dong = 6;
        foreach (var (module, sheet, cuoi) in cacSheet)
        {
            string vung = $"'{sheet}'!$L$3:$L${cuoi}";
            ws.Cell(dong, 1).Value = dong - 5;
            ws.Cell(dong, 2).Value = module;
            ws.Cell(dong, 3).Value = sheet;
            ws.Cell(dong, 3).SetHyperlink(new XLHyperlink($"'{sheet}'!A1"));
            ws.Cell(dong, 4).FormulaA1 = $"COUNTA({vung})";
            ws.Cell(dong, 5).FormulaA1 = $"COUNTIF({vung},\"Pass\")";
            ws.Cell(dong, 6).FormulaA1 = $"COUNTIF({vung},\"Fail\")";
            ws.Cell(dong, 7).FormulaA1 = $"COUNTIF({vung},\"Skip\")";
            ws.Cell(dong, 8).FormulaA1 = $"IF(E{dong}+F{dong}=0,\"-\",E{dong}/(E{dong}+F{dong}))";
            dong++;
        }

        ws.Cell(dong, 2).Value = "TỔNG CỘNG";
        foreach (char c in "DEFG") ws.Cell($"{c}{dong}").FormulaA1 = $"SUM({c}6:{c}{dong - 1})";
        ws.Cell(dong, 8).FormulaA1 = $"IF(E{dong}+F{dong}=0,\"-\",E{dong}/(E{dong}+F{dong}))";
        ws.Range(dong, 1, dong, 8).Style.Font.SetBold(true).Fill.SetBackgroundColor(XLColor.FromHtml("#DDEBF7"));

        KeVien(ws.Range(6, 1, dong, 8));
        ws.Range(6, 8, dong, 8).Style.NumberFormat.Format = "0.0%";
        foreach (int c in new[] { 1, 4, 5, 6, 7, 8 })
            ws.Range(6, c, dong, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(dong + 2, 1).Value = "Tỷ lệ Pass chỉ tính trên các ca đã chạy (Pass và Fail), không tính ca Skip.";

        double[] rong = { 6, 24, 28, 10, 10, 10, 10, 14 };
        for (int c = 0; c < rong.Length; c++) ws.Column(c + 1).Width = rong[c];
        TrangIn(ws);
    }

    private static void TieuDe(IXLWorksheet ws, string chu, int soCot)
    {
        ws.Cell(1, 1).Value = chu;
        var r = ws.Range(1, 1, 1, soCot).Merge();
        r.Style.Font.SetBold(true).Font.SetFontSize(13).Font.SetFontColor(XLColor.White);
        r.Style.Fill.SetBackgroundColor(xanhDam);
        CanGiua(r);
        ws.Row(1).Height = 32;
    }

    private static void DauBang(IXLRange r)
    {
        r.Style.Font.SetBold(true).Font.SetFontSize(11).Font.SetFontColor(XLColor.White);
        r.Style.Fill.SetBackgroundColor(xanh);
        r.Style.Alignment.WrapText = true;
        CanGiua(r);
        KeVien(r);
        r.FirstRow().WorksheetRow().Height = 32;
    }

    private static void CanGiua(IXLRange r)
    {
        r.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        r.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }

    private static void KeVien(IXLRange r)
    {
        r.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        r.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
    }

    private static void TrangIn(IXLWorksheet ws)
    {
        ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        ws.PageSetup.PaperSize = XLPaperSize.A4Paper;
        ws.PageSetup.FitToPages(1, 0);
    }

    private static XLColor Mau(string ketQua) => XLColor.FromHtml(ketQua switch
    {
        "Pass" => "#E2EFDA",
        "Fail" => "#F8CBAD",
        _ => "#FFF2CC"
    });

    private static string TenSheet(string module) => module switch
    {
        "Xác thực" => "XacThuc",
        "Đăng ký" => "DangKy",
        "Mua vé nhanh" => "MuaVeNhanh",
        "Phim và lịch chiếu" => "Phim_LichChieu",
        "Bắp nước" => "BapNuoc",
        "Trang chủ" => "TrangChu",
        _ => "Khac"
    };

    private static string CatNgan(string s) => s.Length <= 1000 ? s : s[..1000] + "...";

    // Uoc luong so dong chu trong o de dat chieu cao
    private static int SoDong(string s, double rong) =>
        s.Split('\n').Sum(d => Math.Max(1, (int)Math.Ceiling(d.Length / (rong * 0.95))));

    /// <summary>Thu muc chua file .slnx; khong thay thi dung thu muc bin.</summary>
    private static string ThuMucGoc()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (d.GetFiles("*.slnx").Length > 0) return d.FullName;
        return AppContext.BaseDirectory;
    }
}
