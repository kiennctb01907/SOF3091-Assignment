# Chuyen file ket qua .trx cua "dotnet test" thanh file Excel (.xlsx), khong can cai them gi.
# Chay sau khi da xuat .trx:   .\tools\XuatExcel.ps1
# Doi file:                    .\tools\XuatExcel.ps1 -Trx TestResults\ketqua.trx -Out TestResults\baocao.xlsx
param(
    [string]$Trx = 'TestResults\ketqua.trx',
    [string]$Out = 'TestResults\baocao.xlsx'
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
$inv = [Globalization.CultureInfo]::InvariantCulture
$Trx = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Trx)
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)
if (-not (Test-Path -LiteralPath $Trx)) { throw "Không thấy file $Trx. Hãy chạy dotnet test có --logger trx trước." }

# ----- Doc file .trx -----
$xml = New-Object Xml.XmlDocument
$xml.Load($Trx)
$ns = New-Object Xml.XmlNamespaceManager $xml.NameTable
$ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')
$lopTheoId = @{}
foreach ($u in $xml.SelectNodes('//t:UnitTest', $ns)) {
    $m = $u.SelectSingleNode('t:TestMethod', $ns)
    if ($m) { $lopTheoId[$u.GetAttribute('id')] = $m.GetAttribute('className').Split('.')[-1] }
}
$tenKetQua = @{ Passed = 'Đạt'; Failed = 'Rớt'; NotExecuted = 'Không chạy' }
$ds = @(foreach ($r in $xml.SelectNodes('//t:UnitTestResult', $ns)) {
    $kq = $r.GetAttribute('outcome')
    $giay = 0.0
    if ($r.GetAttribute('duration')) { $giay = [TimeSpan]::Parse($r.GetAttribute('duration'), $inv).TotalSeconds }
    $msg = $r.SelectSingleNode('t:Output/t:ErrorInfo/t:Message', $ns)
    [pscustomobject]@{
        Ten    = $r.GetAttribute('testName')
        Lop    = [string]$lopTheoId[$r.GetAttribute('testId')]
        KetQua = $(if ($tenKetQua.ContainsKey($kq)) { $tenKetQua[$kq] } else { $kq })
        Giay   = [Math]::Round($giay, 2)
        GhiChu = $(if ($msg) { $msg.InnerText.Trim() } else { '' })
    }
}) | Sort-Object Lop, Ten
$ds = @($ds)
if ($ds.Count -eq 0) { throw "File $Trx không có kết quả test nào." }
$times = $xml.SelectSingleNode('//t:Times', $ns)
$batDau = [DateTimeOffset]::Parse($times.GetAttribute('start'), $inv).DateTime.ToOADate()
$ketThuc = [DateTimeOffset]::Parse($times.GetAttribute('finish'), $inv).DateTime.ToOADate()

# ----- Ham tao o. Chu luon ghi dang inlineStr nen khong bi hieu nham thanh cong thuc -----
function Get-So([double]$n) { $n.ToString('R', $inv) }
function New-Chu([string]$o, [string]$chu, [int]$s) {
    $sach = [regex]::Replace($chu, '[\x00-\x08\x0B\x0C\x0E-\x1F\uD800-\uDFFF￾￿]', '')
    if ($sach.Length -gt 32000) { $sach = $sach.Substring(0, 32000) }
    "<c r=`"$o`" s=`"$s`" t=`"inlineStr`"><is><t xml:space=`"preserve`">$([Security.SecurityElement]::Escape($sach))</t></is></c>"
}
function New-So([string]$o, [double]$n, [int]$s) { "<c r=`"$o`" s=`"$s`"><v>$(Get-So $n)</v></c>" }
function New-CongThuc([string]$o, [string]$ct, [double]$n, [int]$s) {
    "<c r=`"$o`" s=`"$s`"><f>$([Security.SecurityElement]::Escape($ct))</f><v>$(Get-So $n)</v></c>"
}
function Get-Dem($nhom, [string]$kq) { @($nhom | Where-Object { $_.KetQua -eq $kq }).Count }

# Kieu o: 0 thuong, 1 tieu de, 2 dau bang, 3 chu co vien, 4 so nguyen, 5 so le, 6 phan tram, 7 ngay gio, 8 dat, 9 rot, 10 khong chay
$kieu = @{ 'Đạt' = 8; 'Rớt' = 9; 'Không chạy' = 10 }
$cuoi = $ds.Count + 1
$vKQ = "'Chi tiết'!`$D`$2:`$D`$$cuoi"
$vLop = "'Chi tiết'!`$C`$2:`$C`$$cuoi"
$vGiay = "'Chi tiết'!`$E`$2:`$E`$$cuoi"

# ----- Sheet Chi tiet -----
$ct = New-Object Text.StringBuilder
$dau = 'STT', 'Tên ca test', 'Lớp test', 'Kết quả', 'Thời gian (giây)', 'Lý do / thông báo lỗi'
[void]$ct.Append('<row r="1">')
for ($i = 0; $i -lt $dau.Count; $i++) { [void]$ct.Append((New-Chu "$([char](65 + $i))1" $dau[$i] 2)) }
[void]$ct.Append('</row>')
for ($i = 0; $i -lt $ds.Count; $i++) {
    $h = $i + 2; $d = $ds[$i]
    $sk = $(if ($kieu.ContainsKey($d.KetQua)) { $kieu[$d.KetQua] } else { 3 })
    [void]$ct.Append("<row r=`"$h`">" + (New-So "A$h" ($i + 1) 4) + (New-Chu "B$h" $d.Ten 3) + (New-Chu "C$h" $d.Lop 3) +
        (New-Chu "D$h" $d.KetQua $sk) + (New-So "E$h" $d.Giay 5) + (New-Chu "F$h" $d.GhiChu 3) + '</row>')
}

# ----- Sheet Tong hop (dung cong thuc; gia tri tinh san de xem duoc ca khi chua tinh lai) -----
$tong = $ds.Count
$dat = Get-Dem $ds 'Đạt'; $rot = Get-Dem $ds 'Rớt'; $kc = Get-Dem $ds 'Không chạy'
$khac = $tong - $dat - $rot - $kc
$tyLe = $(if ($dat + $rot + $khac) { $dat / ($dat + $rot + $khac) } else { 0 })
$th = New-Object Text.StringBuilder
[void]$th.Append('<row r="1">' + (New-Chu 'A1' 'BÁO CÁO KẾT QUẢ TEST - FPOLY CINEMA' 1) + '</row>')
[void]$th.Append('<row r="3">' + (New-Chu 'A3' 'Nội dung' 2) + (New-Chu 'B3' 'Giá trị' 2) + '</row>')
$dong = @(
    @('Tổng số ca trong file kết quả', "COUNTA($vKQ)", $tong, 4),
    @('Đạt', "COUNTIF($vKQ,`"Đạt`")", $dat, 4),
    @('Rớt', "COUNTIF($vKQ,`"Rớt`")", $rot, 4),
    @('Không chạy (bỏ qua hoặc [Explicit])', "COUNTIF($vKQ,`"Không chạy`")", $kc, 4),
    @('Kết quả khác', 'B4-B5-B6-B7', $khac, 4),
    @('Tỷ lệ đạt (trên số ca đã chạy)', 'IF(B4-B7=0,0,B5/(B4-B7))', $tyLe, 6)
)
$h = 4
foreach ($x in $dong) {
    [void]$th.Append("<row r=`"$h`">" + (New-Chu "A$h" $x[0] 3) + (New-CongThuc "B$h" $x[1] $x[2] $x[3]) + '</row>')
    $h++
}
[void]$th.Append("<row r=`"10`">" + (New-Chu 'A10' 'Bắt đầu' 3) + (New-So 'B10' $batDau 7) + '</row>')
[void]$th.Append("<row r=`"11`">" + (New-Chu 'A11' 'Kết thúc' 3) + (New-So 'B11' $ketThuc 7) + '</row>')
[void]$th.Append("<row r=`"12`">" + (New-Chu 'A12' 'Thời gian chạy cả bộ (giây)' 3) + (New-CongThuc 'B12' '(B11-B10)*86400' (($ketThuc - $batDau) * 86400) 5) + '</row>')

$dauLop = 'Lớp test', 'Tổng', 'Đạt', 'Rớt', 'Không chạy', 'Tổng thời gian các ca (giây)'
[void]$th.Append('<row r="14">')
for ($i = 0; $i -lt $dauLop.Count; $i++) { [void]$th.Append((New-Chu "$([char](65 + $i))14" $dauLop[$i] 2)) }
[void]$th.Append('</row>')
$h = 15
foreach ($g in ($ds | Group-Object Lop | Sort-Object Name)) {
    $giayLop = ($g.Group | Measure-Object Giay -Sum).Sum
    [void]$th.Append("<row r=`"$h`">" + (New-Chu "A$h" $g.Name 3) +
        (New-CongThuc "B$h" "COUNTIF($vLop,A$h)" $g.Count 4) +
        (New-CongThuc "C$h" "COUNTIFS($vLop,A$h,$vKQ,`"Đạt`")" (Get-Dem $g.Group 'Đạt') 4) +
        (New-CongThuc "D$h" "COUNTIFS($vLop,A$h,$vKQ,`"Rớt`")" (Get-Dem $g.Group 'Rớt') 4) +
        (New-CongThuc "E$h" "COUNTIFS($vLop,A$h,$vKQ,`"Không chạy`")" (Get-Dem $g.Group 'Không chạy') 4) +
        (New-CongThuc "F$h" "SUMIF($vLop,A$h,$vGiay)" $giayLop 5) + '</row>')
    $h++
}
[void]$th.Append("<row r=`"$($h + 1)`">" + (New-Chu "A$($h + 1)" "Nguồn: $([IO.Path]::GetFileName($Trx)). Các ca chạy song song nên tổng thời gian các ca có thể lớn hơn thời gian chạy cả bộ." 0) + '</row>')

# ----- Dong goi thanh .xlsx -----
$x = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
$m = 'http://schemas.openxmlformats.org/spreadsheetml/2006/main'
$rel = 'http://schemas.openxmlformats.org/officeDocument/2006/relationships'
$pkg = 'http://schemas.openxmlformats.org/package/2006'
$loai = 'application/vnd.openxmlformats-officedocument.spreadsheetml'
$font = '<name val="Times New Roman"/>'
$vien = '<left style="thin"/><right style="thin"/><top style="thin"/><bottom style="thin"/><diagonal/>'
function New-Xf([int]$so, [int]$f, [int]$nen, [int]$v, [string]$canh) {
    "<xf numFmtId=`"$so`" fontId=`"$f`" fillId=`"$nen`" borderId=`"$v`" xfId=`"0`" applyNumberFormat=`"1`" applyFont=`"1`" applyFill=`"1`" applyBorder=`"1`" applyAlignment=`"1`"><alignment $canh/></xf>"
}
$giua = 'horizontal="center" vertical="center"'
$xfs = (New-Xf 0 0 0 0 'vertical="center"') + (New-Xf 0 1 0 0 'vertical="center"') + (New-Xf 0 2 2 1 "$giua wrapText=`"1`"") +
    (New-Xf 0 0 0 1 'vertical="center" wrapText="1"') + (New-Xf 1 0 0 1 $giua) + (New-Xf 2 0 0 1 'horizontal="right" vertical="center"') +
    (New-Xf 164 0 0 1 $giua) + (New-Xf 165 0 0 1 $giua) + (New-Xf 0 0 3 1 $giua) + (New-Xf 0 0 4 1 $giua) + (New-Xf 0 0 5 1 $giua)
function New-Nen([string]$mau) { "<fill><patternFill patternType=`"solid`"><fgColor rgb=`"FF$mau`"/><bgColor indexed=`"64`"/></patternFill></fill>" }
$trang = '<pageMargins left="0.5" right="0.5" top="0.6" bottom="0.6" header="0.3" footer="0.3"/><pageSetup paperSize="9" orientation="landscape" fitToWidth="1" fitToHeight="0"/>'
$vua = '<sheetPr><pageSetUpPr fitToPage="1"/></sheetPr>'
$files = [ordered]@{
    '[Content_Types].xml' = "$x<Types xmlns=`"$pkg/content-types`"><Default Extension=`"rels`" ContentType=`"application/vnd.openxmlformats-package.relationships+xml`"/><Default Extension=`"xml`" ContentType=`"application/xml`"/><Override PartName=`"/xl/workbook.xml`" ContentType=`"$loai.sheet.main+xml`"/><Override PartName=`"/xl/worksheets/sheet1.xml`" ContentType=`"$loai.worksheet+xml`"/><Override PartName=`"/xl/worksheets/sheet2.xml`" ContentType=`"$loai.worksheet+xml`"/><Override PartName=`"/xl/styles.xml`" ContentType=`"$loai.styles+xml`"/></Types>"
    '_rels/.rels' = "$x<Relationships xmlns=`"$pkg/relationships`"><Relationship Id=`"rId1`" Type=`"$rel/officeDocument`" Target=`"xl/workbook.xml`"/></Relationships>"
    'xl/workbook.xml' = "$x<workbook xmlns=`"$m`" xmlns:r=`"$rel`"><sheets><sheet name=`"Tổng hợp`" sheetId=`"1`" r:id=`"rId1`"/><sheet name=`"Chi tiết`" sheetId=`"2`" r:id=`"rId2`"/></sheets><definedNames><definedName name=`"_xlnm._FilterDatabase`" localSheetId=`"1`" hidden=`"1`">'Chi tiết'!`$A`$1:`$F`$$cuoi</definedName><definedName name=`"_xlnm.Print_Titles`" localSheetId=`"1`">'Chi tiết'!`$1:`$1</definedName></definedNames><calcPr calcId=`"191029`" fullCalcOnLoad=`"1`"/></workbook>"
    'xl/_rels/workbook.xml.rels' = "$x<Relationships xmlns=`"$pkg/relationships`"><Relationship Id=`"rId1`" Type=`"$rel/worksheet`" Target=`"worksheets/sheet1.xml`"/><Relationship Id=`"rId2`" Type=`"$rel/worksheet`" Target=`"worksheets/sheet2.xml`"/><Relationship Id=`"rId3`" Type=`"$rel/styles`" Target=`"styles.xml`"/></Relationships>"
    'xl/styles.xml' = "$x<styleSheet xmlns=`"$m`"><numFmts count=`"2`"><numFmt numFmtId=`"164`" formatCode=`"0.0%`"/><numFmt numFmtId=`"165`" formatCode=`"dd/mm/yyyy hh:mm:ss`"/></numFmts><fonts count=`"3`"><font><sz val=`"12`"/>$font</font><font><b/><sz val=`"16`"/>$font</font><font><b/><sz val=`"12`"/>$font</font></fonts><fills count=`"6`"><fill><patternFill patternType=`"none`"/></fill><fill><patternFill patternType=`"gray125`"/></fill>$(New-Nen 'D9E2F3')$(New-Nen 'C6EFCE')$(New-Nen 'FFC7CE')$(New-Nen 'FFEB9C')</fills><borders count=`"2`"><border><left/><right/><top/><bottom/><diagonal/></border><border>$vien</border></borders><cellStyleXfs count=`"1`"><xf numFmtId=`"0`" fontId=`"0`" fillId=`"0`" borderId=`"0`"/></cellStyleXfs><cellXfs count=`"11`">$xfs</cellXfs><cellStyles count=`"1`"><cellStyle name=`"Normal`" xfId=`"0`" builtinId=`"0`"/></cellStyles></styleSheet>"
    'xl/worksheets/sheet1.xml' = "$x<worksheet xmlns=`"$m`">$vua<sheetViews><sheetView showGridLines=`"0`" tabSelected=`"1`" workbookViewId=`"0`"/></sheetViews><cols><col min=`"1`" max=`"1`" width=`"42`" customWidth=`"1`"/><col min=`"2`" max=`"2`" width=`"24`" customWidth=`"1`"/><col min=`"3`" max=`"5`" width=`"14`" customWidth=`"1`"/><col min=`"6`" max=`"6`" width=`"30`" customWidth=`"1`"/></cols><sheetData>$th</sheetData>$trang</worksheet>"
    'xl/worksheets/sheet2.xml' = "$x<worksheet xmlns=`"$m`">$vua<sheetViews><sheetView workbookViewId=`"0`"><pane ySplit=`"1`" topLeftCell=`"A2`" activePane=`"bottomLeft`" state=`"frozen`"/></sheetView></sheetViews><cols><col min=`"1`" max=`"1`" width=`"7`" customWidth=`"1`"/><col min=`"2`" max=`"2`" width=`"58`" customWidth=`"1`"/><col min=`"3`" max=`"3`" width=`"20`" customWidth=`"1`"/><col min=`"4`" max=`"4`" width=`"15`" customWidth=`"1`"/><col min=`"5`" max=`"5`" width=`"18`" customWidth=`"1`"/><col min=`"6`" max=`"6`" width=`"62`" customWidth=`"1`"/></cols><sheetData>$ct</sheetData><autoFilter ref=`"A1:F$cuoi`"/>$trang</worksheet>"
}
$thuMuc = [IO.Path]::GetDirectoryName($Out)
if ($thuMuc -and -not (Test-Path -LiteralPath $thuMuc)) { [void][IO.Directory]::CreateDirectory($thuMuc) }
try { $fs = [IO.File]::Open($Out, [IO.FileMode]::Create) }
catch [IO.IOException] { throw "Không ghi được $Out. Nếu file đang mở trong Excel, hãy đóng lại rồi chạy lại lệnh." }
try {
    $zip = New-Object IO.Compression.ZipArchive($fs, [IO.Compression.ZipArchiveMode]::Create)
    foreach ($ten in $files.Keys) {
        $w = New-Object IO.StreamWriter($zip.CreateEntry($ten).Open(), (New-Object Text.UTF8Encoding($false)))
        $w.Write([string]$files[$ten])
        $w.Dispose()
    }
    $zip.Dispose()
}
finally { $fs.Dispose() }
Write-Host "Đã tạo: $Out"
Write-Host "Tổng $tong ca: $dat đạt, $rot rớt, $kc không chạy."
