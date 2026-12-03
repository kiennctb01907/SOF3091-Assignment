/*
  Tạo bảng dbo.Account: dữ liệu đầu vào (dataInput) cho 10 ca đăng nhập.

  Cách chạy trong SSMS:
    1. Kết nối tới SQL Server trên máy (localhost).
    2. Web phải chạy ít nhất một lần với CSDL FPolyCinema_SeleniumTest để có bảng Users.
    3. Điền mật khẩu của các tài khoản mẫu vào dòng DECLARE @MatKhau bên dưới.
    4. Bấm Execute (F5). Chạy xong thì xóa mật khẩu vừa điền, không lưu và không đưa lên GitHub.

  Chạy lại chỉ thêm những ca còn thiếu, không ghi đè dòng đã có.
  Bảng này lưu mật khẩu dạng chữ thường để test nhập được, nên chỉ dùng cho CSDL test.
*/
USE FPolyCinema_SeleniumTest;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @MatKhau nvarchar(100) = N'DIEN_MAT_KHAU_VAO_DAY';

-- ===== Kiểm tra trước, sai thì dừng và không thay đổi gì =====
-- Nếu lệnh USE ở trên bị lỗi thì vẫn đang ở CSDL khác, nên phải kiểm tra lại
IF DB_NAME() <> N'FPolyCinema_SeleniumTest'
BEGIN
    RAISERROR(N'Đang ở sai CSDL. Chỉ được chạy trong FPolyCinema_SeleniumTest.', 16, 1);
    RETURN;
END;

IF @MatKhau = N'' OR @MatKhau = N'DIEN_MAT_KHAU_VAO_DAY'
BEGIN
    RAISERROR(N'Chưa điền mật khẩu của các tài khoản mẫu vào biến @MatKhau.', 16, 1);
    RETURN;
END;

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    RAISERROR(N'Chưa có bảng Users. Hãy chạy web một lần với CSDL này trước.', 16, 1);
    RETURN;
END;

-- ===== Lấy email theo vai trò (đang hoạt động, không phải đổi mật khẩu) =====
DECLARE @QuanLy nvarchar(256), @TruongCa nvarchar(256), @ThuNgan nvarchar(256),
        @SoatVe nvarchar(256), @Khach1 nvarchar(256), @Khach2 nvarchar(256);

WITH TaiKhoan AS (
    SELECT Email, Role, ROW_NUMBER() OVER (PARTITION BY Role ORDER BY Id) AS ThuTu
    FROM dbo.Users
    WHERE Active = 1 AND MustChangePassword = 0
)
SELECT @QuanLy   = MAX(CASE WHEN Role = 'Manager'         AND ThuTu = 1 THEN Email END),
       @TruongCa = MAX(CASE WHEN Role = 'ShiftManager'    AND ThuTu = 1 THEN Email END),
       @ThuNgan  = MAX(CASE WHEN Role = 'POSCashier'      AND ThuTu = 1 THEN Email END),
       @SoatVe   = MAX(CASE WHEN Role = 'TicketInspector' AND ThuTu = 1 THEN Email END),
       @Khach1   = MAX(CASE WHEN Role = 'Customer'        AND ThuTu = 1 THEN Email END),
       @Khach2   = MAX(CASE WHEN Role = 'Customer'        AND ThuTu = 2 THEN Email END)
FROM TaiKhoan;

IF @QuanLy IS NULL OR @TruongCa IS NULL OR @ThuNgan IS NULL
   OR @SoatVe IS NULL OR @Khach1 IS NULL OR @Khach2 IS NULL
BEGIN
    RAISERROR(N'Bảng Users thiếu tài khoản. Cần 1 Manager, 1 ShiftManager, 1 POSCashier, 1 TicketInspector và 2 Customer.', 16, 1);
    RETURN;
END;

-- ===== Tạo bảng nếu chưa có =====
IF OBJECT_ID(N'dbo.Account', N'U') IS NULL
CREATE TABLE dbo.Account (
    MaTC            varchar(20)   NOT NULL CONSTRAINT PK_Account PRIMARY KEY,  -- mã ca test
    TenTC           nvarchar(200) NOT NULL,                                    -- tên ca test
    DieuKien        nvarchar(200) NOT NULL,                                    -- điều kiện tiên quyết
    Email           nvarchar(256) NOT NULL,                                    -- dữ liệu đầu vào
    MatKhau         nvarchar(100) NOT NULL,                                    -- dữ liệu đầu vào
    ThanhCong       bit           NOT NULL,                                    -- 1: đăng nhập được, 0: bị từ chối
    TrangMongDoi    nvarchar(200) NOT NULL,                                    -- trang mở ra sau khi đăng nhập
    TieuDeMongDoi   nvarchar(200) NOT NULL,
    ThongBaoMongDoi nvarchar(300) NOT NULL,                                    -- thông báo khi bị từ chối
    Loai            nvarchar(50)  NOT NULL,
    UuTien          nvarchar(20)  NOT NULL,
    KichHoat        bit           NOT NULL CONSTRAINT DF_Account_KichHoat DEFAULT 1  -- 0: không chạy ca này
);

-- ===== Thêm những ca còn thiếu =====
-- Trưởng ca và thu ngân chưa mở ca làm thì web chuyển tới /pos/open-shift
INSERT INTO dbo.Account
    (MaTC, TenTC, DieuKien, Email, MatKhau, ThanhCong, TrangMongDoi, TieuDeMongDoi, ThongBaoMongDoi, Loai, UuTien)
SELECT v.MaTC, v.TenTC, v.DieuKien, v.Email, v.MatKhau, v.ThanhCong, v.TrangMongDoi, v.TieuDeMongDoi,
       v.ThongBaoMongDoi, v.Loai, v.UuTien
FROM (VALUES
    ('TC_AUTH_001', N'Quản lý đăng nhập → /admin', N'Có tài khoản Manager đang hoạt động',
        @QuanLy, @MatKhau, 1, N'/admin', N'Bảng điều khiển · FPoly Cinema', N'', N'Chức năng', N'Cao'),
    ('TC_AUTH_002', N'Trưởng ca đăng nhập → /pos/open-shift', N'Có tài khoản ShiftManager đang hoạt động, chưa mở ca',
        @TruongCa, @MatKhau, 1, N'/pos/open-shift', N'Mở ca · FPoly Cinema', N'', N'Chức năng', N'Cao'),
    ('TC_AUTH_003', N'Thu ngân đăng nhập → /pos/open-shift', N'Có tài khoản POSCashier đang hoạt động, chưa mở ca',
        @ThuNgan, @MatKhau, 1, N'/pos/open-shift', N'Mở ca · FPoly Cinema', N'', N'Chức năng', N'Cao'),
    ('TC_AUTH_004', N'Soát vé đăng nhập → /pos/gate-inspector', N'Có tài khoản TicketInspector đang hoạt động',
        @SoatVe, @MatKhau, 1, N'/pos/gate-inspector', N'Máy soát vé · FPoly Cinema', N'', N'Chức năng', N'Cao'),
    ('TC_AUTH_005', N'Khách hàng đăng nhập → trang chủ', N'Có tài khoản Customer đang hoạt động',
        @Khach1, @MatKhau, 1, N'/', N'Trang chủ · FPoly Cinema', N'', N'Chức năng', N'Cao'),
    ('TC_AUTH_006', N'Khách hàng thứ hai đăng nhập → trang chủ', N'Có tài khoản Customer đang hoạt động',
        @Khach2, @MatKhau, 1, N'/', N'Trang chủ · FPoly Cinema', N'', N'Chức năng', N'Trung bình'),
    ('TC_AUTH_007', N'Sai mật khẩu → ở lại trang đăng nhập', N'Tài khoản khách thứ hai chưa bị khóa tạm',
        @Khach2, N'SaiMatKhau_001', 0, N'', N'', N'Email hoặc mật khẩu chưa đúng.', N'Ca lỗi', N'Cao'),
    ('TC_AUTH_008', N'Email không tồn tại → ở lại trang đăng nhập', N'Email không có trong CSDL và chưa bị khóa tạm',
        N'khong-ton-tai@example.com', N'SaiMatKhau_001', 0, N'', N'', N'Email hoặc mật khẩu chưa đúng.', N'Ca lỗi', N'Cao'),
    ('TC_AUTH_009', N'Bỏ trống mật khẩu → báo lỗi', N'Chưa đăng nhập',
        @Khach1, N'', 0, N'', N'', N'Bạn chưa nhập mật khẩu.', N'Ca biên', N'Trung bình'),
    ('TC_AUTH_010', N'Bỏ trống email → báo lỗi', N'Chưa đăng nhập',
        N'', N'SaiMatKhau_001', 0, N'', N'', N'Bạn chưa nhập email.', N'Ca biên', N'Trung bình')
) AS v (MaTC, TenTC, DieuKien, Email, MatKhau, ThanhCong, TrangMongDoi, TieuDeMongDoi, ThongBaoMongDoi, Loai, UuTien)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Account AS a WHERE a.MaTC = v.MaTC);

PRINT N'Đã thêm ' + CAST(@@ROWCOUNT AS nvarchar(10)) + N' ca.';

-- ===== Xem kết quả (không hiện mật khẩu) =====
SELECT MaTC, TenTC, Email,
       CASE WHEN MatKhau = N'' THEN N'(trống)' ELSE N'***' END AS MatKhau,
       ThanhCong, TrangMongDoi, TieuDeMongDoi, ThongBaoMongDoi, Loai, UuTien, KichHoat
FROM dbo.Account
ORDER BY MaTC;
GO
