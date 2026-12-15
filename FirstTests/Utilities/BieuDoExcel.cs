using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace FirstTests.Utilities;

/// <summary>
/// Them bieu do tron Pass/Fail/Skip vao sheet TONG QUAN. ClosedXML chua tao duoc bieu do nen phai mo lai file
/// bang OpenXml (thu vien di kem ClosedXML). Bieu do tro vao dong TONG CONG nen sua ket qua thi hinh doi theo.
/// </summary>
public static class BieuDoExcel
{
    private static readonly (string Ten, string Mau)[] loai =
        { ("Pass", "3C9A4A"), ("Fail", "D1382C"), ("Skip", "E0A100") };

    /// <param name="dongTong">Dong TONG CONG: cot E, F, G la so Pass, Fail, Skip; ten cot nam o dong 5.</param>
    public static void Them(string file, string tenSheet, int dongTong, List<DongKetQua> tatCa)
    {
        using var doc = SpreadsheetDocument.Open(file, true);
        var wbPart = doc.WorkbookPart!;
        var sheet = wbPart.Workbook.Descendants<Sheet>().Single(s => s.Name == tenSheet);
        var wsPart = (WorksheetPart)wbPart.GetPartById(sheet.Id!);

        var drawing = wsPart.AddNewPart<DrawingsPart>();
        var chart = drawing.AddNewPart<ChartPart>();
        Ghi(chart, XmlBieuDo(tenSheet, dongTong, loai.Select(l => tatCa.Count(d => d.KetQua == l.Ten)).ToArray()));
        Ghi(drawing, XmlViTri(dongTong + 3, drawing.GetIdOfPart(chart)));

        // AddChild xep the drawing dung thu tu (truoc tableParts); Append dat o cuoi thi Excel khong mo duoc file
        wsPart.Worksheet.AddChild(new Drawing { Id = wsPart.GetIdOfPart(drawing) });
        wsPart.Worksheet.Save();
    }

    private static void Ghi(OpenXmlPart part, string xml)
    {
        using var s = new MemoryStream(Encoding.UTF8.GetBytes(xml));
        part.FeedData(s);
    }

    private static string XmlBieuDo(string sheet, int dong, int[] so)
    {
        string mau = string.Concat(loai.Select((l, i) =>
            $"<c:dPt><c:idx val=\"{i}\"/><c:bubble3D val=\"0\"/><c:spPr><a:solidFill><a:srgbClr val=\"{l.Mau}\"/></a:solidFill>" +
            "<a:ln w=\"12700\"><a:solidFill><a:srgbClr val=\"FFFFFF\"/></a:solidFill></a:ln></c:spPr></c:dPt>"));
        string ten = string.Concat(loai.Select((l, i) => $"<c:pt idx=\"{i}\"><c:v>{l.Ten}</c:v></c:pt>"));
        string giaTri = string.Concat(so.Select((n, i) => $"<c:pt idx=\"{i}\"><c:v>{n}</c:v></c:pt>"));

        // Dinh dang nhan "0;;;" de phan bang 0 khong hien chu so 0 len hinh
        return $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <c:chartSpace xmlns:c="http://schemas.openxmlformats.org/drawingml/2006/chart" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main">
            <c:roundedCorners val="0"/>
            <c:chart>
            <c:title><c:tx><c:rich><a:bodyPr/><a:p><a:pPr><a:defRPr sz="1300" b="1"/></a:pPr><a:r><a:rPr lang="vi-VN" sz="1300" b="1"/><a:t>Số ca Pass, Fail, Skip</a:t></a:r></a:p></c:rich></c:tx><c:overlay val="0"/></c:title>
            <c:autoTitleDeleted val="0"/>
            <c:plotArea><c:layout/>
            <c:pieChart><c:varyColors val="1"/>
            <c:ser><c:idx val="0"/><c:order val="0"/>{mau}
            <c:dLbls><c:numFmt formatCode="0;;;" sourceLinked="0"/><c:spPr><a:noFill/></c:spPr><c:txPr><a:bodyPr/><a:p><a:pPr><a:defRPr sz="1300" b="1"><a:solidFill><a:srgbClr val="FFFFFF"/></a:solidFill></a:defRPr></a:pPr><a:endParaRPr lang="vi-VN"/></a:p></c:txPr><c:dLblPos val="ctr"/><c:showLegendKey val="0"/><c:showVal val="1"/><c:showCatName val="0"/><c:showSerName val="0"/><c:showPercent val="0"/><c:showBubbleSize val="0"/></c:dLbls>
            <c:cat><c:strRef><c:f>'{sheet}'!$E$5:$G$5</c:f><c:strCache><c:ptCount val="3"/>{ten}</c:strCache></c:strRef></c:cat>
            <c:val><c:numRef><c:f>'{sheet}'!$E${dong}:$G${dong}</c:f><c:numCache><c:formatCode>General</c:formatCode><c:ptCount val="3"/>{giaTri}</c:numCache></c:numRef></c:val>
            </c:ser><c:firstSliceAng val="0"/></c:pieChart>
            </c:plotArea>
            <c:legend><c:legendPos val="r"/><c:overlay val="0"/></c:legend>
            <c:plotVisOnly val="1"/>
            </c:chart>
            </c:chartSpace>
            """;
    }

    // Dat bieu do duoi bang tong quan, tu cot B den cot F
    private static string XmlViTri(int dongTren, string idBieuDo) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <xdr:wsDr xmlns:xdr="http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main">
        <xdr:twoCellAnchor>
        <xdr:from><xdr:col>1</xdr:col><xdr:colOff>0</xdr:colOff><xdr:row>{dongTren}</xdr:row><xdr:rowOff>0</xdr:rowOff></xdr:from>
        <xdr:to><xdr:col>5</xdr:col><xdr:colOff>0</xdr:colOff><xdr:row>{dongTren + 19}</xdr:row><xdr:rowOff>0</xdr:rowOff></xdr:to>
        <xdr:graphicFrame macro=""><xdr:nvGraphicFramePr><xdr:cNvPr id="2" name="Biểu đồ kết quả" descr="Biểu đồ tròn số ca Pass, Fail, Skip"/><xdr:cNvGraphicFramePr/></xdr:nvGraphicFramePr>
        <xdr:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/></xdr:xfrm>
        <a:graphic><a:graphicData uri="http://schemas.openxmlformats.org/drawingml/2006/chart"><c:chart xmlns:c="http://schemas.openxmlformats.org/drawingml/2006/chart" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" r:id="{idBieuDo}"/></a:graphicData></a:graphic>
        </xdr:graphicFrame><xdr:clientData/>
        </xdr:twoCellAnchor>
        </xdr:wsDr>
        """;
}
