# Tạo bảng dbo.Account (dữ liệu đầu vào cho các ca đăng nhập) trong CSDL test trên máy này.
# Chạy:  powershell -NoProfile -ExecutionPolicy Bypass -File tools\TaoBangAccount.ps1
# Phải chạy web ít nhất một lần với CSDL test này trước, vì email được lấy từ bảng Users theo vai trò.
# Mật khẩu của các tài khoản mẫu được hỏi khi chạy. Script này không ghi sẵn email hay mật khẩu mẫu.
# Chạy lại chỉ thêm những ca còn thiếu, không ghi đè dòng đã sửa.
# Bảng Account lưu mật khẩu dạng chữ thường để test nhập được, nên chỉ dùng cho CSDL test.
param(
    [ValidatePattern('^[A-Za-z0-9_]*Test[A-Za-z0-9_]*$')]   # tên CSDL phải có chữ Test
    [string]$Database = 'FPolyCinema_SeleniumTest',
    [Security.SecureString]$MatKhauMau
)
$ErrorActionPreference = 'Stop'
if (-not $MatKhauMau) { $MatKhauMau = Read-Host 'Mật khẩu của các tài khoản mẫu' -AsSecureString }
$mk = (New-Object Net.NetworkCredential('', $MatKhauMau)).Password
if (-not $mk) { throw 'Chưa nhập mật khẩu.' }

function Open-Sql([string]$db) {
    # Cố định localhost để không ghi nhầm lên máy chủ khác
    $c = New-Object Data.SqlClient.SqlConnection "Server=localhost;Database=$db;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"
    $c.Open()
    $c
}

# Lấy email của tài khoản đang hoạt động và không phải đổi mật khẩu
function Get-Email($conn, [string]$vaiTro, [int]$soLuong) {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = 'SELECT TOP (@n) Email FROM dbo.Users WHERE Role = @r AND Active = 1 AND MustChangePassword = 0 ORDER BY Id'
    [void]$cmd.Parameters.AddWithValue('@n', $soLuong)
    [void]$cmd.Parameters.AddWithValue('@r', $vaiTro)
    $rd = $cmd.ExecuteReader()
    $ds = @(while ($rd.Read()) { $rd.GetString(0) })
    $rd.Close()
    if ($ds.Count -lt $soLuong) { throw "Bảng Users cần ít nhất $soLuong tài khoản $vaiTro dùng được, hiện có $($ds.Count)." }
    $ds
}

try { $c = Open-Sql $Database }
catch { throw "Không mở được CSDL $Database trên localhost. Hãy chạy tools\ChayTestLocalhost.ps1 một lần để web tạo CSDL. Chi tiết: $($_.Exception.Message)" }
try {
    $cmd = $c.CreateCommand()
    $cmd.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.Users', N'U') IS NULL THEN 0 ELSE 1 END"
    if ($cmd.ExecuteScalar() -eq 0) { throw "CSDL $Database chưa có bảng Users. Hãy chạy tools\ChayTestLocalhost.ps1 một lần để web tạo dữ liệu." }
    $quanLy = @(Get-Email $c 'Manager' 1)[0]
    $truongCa = @(Get-Email $c 'ShiftManager' 1)[0]
    $thuNgan = @(Get-Email $c 'POSCashier' 1)[0]
    $soatVe = @(Get-Email $c 'TicketInspector' 1)[0]
    $khach = @(Get-Email $c 'Customer' 2)
}
finally { $c.Dispose() }

$tieuDe = ' · FPoly Cinema'
$loiDangNhap = 'Email hoặc mật khẩu chưa đúng.'
# Mã, tên, điều kiện, email, mật khẩu, thành công, trang, tiêu đề, thông báo, loại, ưu tiên
$cacCa = @(
    @('TC_AUTH_001', 'Quản lý đăng nhập → /admin', 'Có tài khoản Manager đang hoạt động', $quanLy, $mk, 1, '/admin', "Bảng điều khiển$tieuDe", '', 'Chức năng', 'Cao'),
    @('TC_AUTH_002', 'Trưởng ca đăng nhập → /pos/open-shift', 'Có tài khoản ShiftManager đang hoạt động, chưa mở ca', $truongCa, $mk, 1, '/pos/open-shift', "Mở ca$tieuDe", '', 'Chức năng', 'Cao'),
    @('TC_AUTH_003', 'Thu ngân đăng nhập → /pos/open-shift', 'Có tài khoản POSCashier đang hoạt động, chưa mở ca', $thuNgan, $mk, 1, '/pos/open-shift', "Mở ca$tieuDe", '', 'Chức năng', 'Cao'),
    @('TC_AUTH_004', 'Soát vé đăng nhập → /pos/gate-inspector', 'Có tài khoản TicketInspector đang hoạt động', $soatVe, $mk, 1, '/pos/gate-inspector', "Máy soát vé$tieuDe", '', 'Chức năng', 'Cao'),
    @('TC_AUTH_005', 'Khách hàng đăng nhập → trang chủ', 'Có tài khoản Customer đang hoạt động', $khach[0], $mk, 1, '/', "Trang chủ$tieuDe", '', 'Chức năng', 'Cao'),
    @('TC_AUTH_006', 'Khách hàng thứ hai đăng nhập → trang chủ', 'Có tài khoản Customer đang hoạt động', $khach[1], $mk, 1, '/', "Trang chủ$tieuDe", '', 'Chức năng', 'Trung bình'),
    @('TC_AUTH_007', 'Sai mật khẩu → ở lại trang đăng nhập', 'Tài khoản khách thứ hai chưa bị khóa tạm', $khach[1], 'SaiMatKhau_001', 0, '', '', $loiDangNhap, 'Ca lỗi', 'Cao'),
    @('TC_AUTH_008', 'Email không tồn tại → ở lại trang đăng nhập', 'Email không có trong CSDL và chưa bị khóa tạm', 'khong-ton-tai@example.com', 'SaiMatKhau_001', 0, '', '', $loiDangNhap, 'Ca lỗi', 'Cao'),
    @('TC_AUTH_009', 'Bỏ trống mật khẩu → báo lỗi', 'Chưa đăng nhập', $khach[0], '', 0, '', '', 'Bạn chưa nhập mật khẩu.', 'Ca biên', 'Trung bình'),
    @('TC_AUTH_010', 'Bỏ trống email → báo lỗi', 'Chưa đăng nhập', '', 'SaiMatKhau_001', 0, '', '', 'Bạn chưa nhập email.', 'Ca biên', 'Trung bình')
)

$c = Open-Sql $Database
try {
    $cmd = $c.CreateCommand()
    $cmd.CommandText = @'
IF OBJECT_ID(N'dbo.Account', N'U') IS NULL
CREATE TABLE dbo.Account (
    MaTC            varchar(20)   NOT NULL CONSTRAINT PK_Account PRIMARY KEY,
    TenTC           nvarchar(200) NOT NULL,
    DieuKien        nvarchar(200) NOT NULL,
    Email           nvarchar(256) NOT NULL,
    MatKhau         nvarchar(100) NOT NULL,
    ThanhCong       bit           NOT NULL,
    TrangMongDoi    nvarchar(200) NOT NULL,
    TieuDeMongDoi   nvarchar(200) NOT NULL,
    ThongBaoMongDoi nvarchar(300) NOT NULL,
    Loai            nvarchar(50)  NOT NULL,
    UuTien          nvarchar(20)  NOT NULL,
    KichHoat        bit           NOT NULL CONSTRAINT DF_Account_KichHoat DEFAULT 1
);
'@
    [void]$cmd.ExecuteNonQuery()

    $them = 0
    foreach ($ca in $cacCa) {
        $cmd = $c.CreateCommand()
        $cmd.CommandText = @'
IF NOT EXISTS (SELECT 1 FROM dbo.Account WHERE MaTC = @p0)
INSERT INTO dbo.Account (MaTC, TenTC, DieuKien, Email, MatKhau, ThanhCong, TrangMongDoi, TieuDeMongDoi, ThongBaoMongDoi, Loai, UuTien)
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10);
'@
        for ($i = 0; $i -lt $ca.Count; $i++) { [void]$cmd.Parameters.AddWithValue("@p$i", $ca[$i]) }
        if ($cmd.ExecuteNonQuery() -gt 0) { $them++ }
    }
    $cmd = $c.CreateCommand()
    $cmd.CommandText = 'SELECT COUNT(*) FROM dbo.Account'
    Write-Host "Bảng $Database.dbo.Account: thêm $them ca, hiện có $($cmd.ExecuteScalar()) ca."
}
finally { $c.Dispose() }
