# SOF3091 Assignment - Test tự động cho FPoly Cinema

[![tests](https://github.com/kiennctb01907/SOF3091-Assignment/actions/workflows/tests.yml/badge.svg)](https://github.com/kiennctb01907/SOF3091-Assignment/actions/workflows/tests.yml)

Bài assignment môn Kiểm thử nâng cao cùng AI (.NET). Bộ test tự động cho web đặt vé xem phim https://fpolycinema.runasp.net/, viết bằng C#, NUnit và Selenium theo Page Object Model, gồm 26 ca chạy mặc định và 1 ca cố ý không chờ, chạy tự động trên GitHub Actions.

## Dùng gì

- .NET 8, C#
- NUnit 3.14
- Selenium WebDriver + Selenium.Support 4.52 (Selenium Manager tự tải driver nên không cần cài tay)
- Microsoft.Extensions.Configuration để đọc `appsettings.json`
- Google Chrome
- GitHub Actions, Visual Studio, Git

## Cấu trúc

```
SOF3091_Assignment/
├── .github/workflows/tests.yml   chạy test khi push và khi có Pull Request vào main
├── FirstTests/
│   ├── AssemblyInfo.cs   bật chạy song song
│   ├── Config/           appsettings.json, TestConfig, ConfigReader
│   ├── Core/             BaseTest (mở/đóng trình duyệt, ghi log), DriverFactory, DieuHuong (mở trang)
│   ├── Data/             login-validation.json, register-validation.json, TestData
│   ├── Pages/            BasePage và Page của từng trang
│   ├── Tests/            FirstTest, LoginTests, ValidationTests, QuickBuyTests, MovieTests, WaitTests
│   └── Utilities/        Log, ScreenshotHelper
├── docs/
│   ├── Y7_su_dung_AI.md   prompt, bảng giữ/bỏ/sửa, lỗi của AI
│   └── Y8_Y9_git_ci.md    nhánh, xung đột, CI xanh và đỏ
├── evidence/fpoly/         output gốc của các lần chạy
├── screenshots/
└── Bao_cao_Assignment_Y1-Y10.docx
```

Locator chỉ nằm trong thư mục Pages. File test không tự tạo driver và không có URL viết cứng.

## Cách chạy

Máy cần có .NET SDK 8 trở lên, Chrome và Internet.

```bash
git clone https://github.com/kiennctb01907/SOF3091-Assignment.git
cd SOF3091-Assignment
dotnet build FirstTests/FirstTests.csproj
dotnet test FirstTests/FirstTests.csproj
```

Nếu dùng Visual Studio thì mở `SOF3091_Assignment.slnx`, build rồi vào Test Explorer bấm Run All.

Mặc định Chrome chạy ẩn. Muốn xem trình duyệt chạy thì sửa `"Headless": false` trong `FirstTests/Config/appsettings.json`.

### Hai ca cần tài khoản

`DangNhapHopLe_RoiKhoiTrangDangNhap` và `DangNhapTaiKhoanKhongTonTai_VanOTrangDangNhap` chỉ chạy khi đã đặt tài khoản test, chưa đặt thì tự bỏ qua (Skipped). Nên dùng một tài khoản khách riêng để test, không dùng tài khoản nhân viên hay admin. Không ghi tài khoản vào code hay file JSON.

Trên máy, trong PowerShell:

```powershell
$env:TEST_LoginEmail = "email cua tai khoan test"
$env:TEST_LoginPassword = "mat khau cua tai khoan test"
dotnet test FirstTests/FirstTests.csproj --filter "Category=CanTaiKhoan"
```

Trên GitHub: Settings > Secrets and variables > Actions, thêm `TEST_LOGIN_EMAIL` và `TEST_LOGIN_PASSWORD`.

### Một số lệnh khác

```bash
# chỉ chạy nhóm Smoke
dotnet test FirstTests/FirstTests.csproj --filter "Category=Smoke"

# xuất báo cáo .trx và .html
dotnet test FirstTests/FirstTests.csproj --logger "trx;LogFileName=ketqua.trx" --logger "html;LogFileName=baocao.html" --results-directory TestResults

# chạy tuần tự để so thời gian
dotnet test FirstTests/FirstTests.csproj -- NUnit.NumberOfTestWorkers=0

# ca cố ý không chờ ở Y3 (Run All không chạy ca này)
dotnet test FirstTests/FirstTests.csproj --filter "Name=KhongCho_DemNgaySauKhiChonPhim"
```

Nhật ký nằm ở `FirstTests/bin/Debug/net8.0/logs/test-run.log`, ảnh chụp khi test rớt nằm ở `FirstTests/bin/Debug/net8.0/failed-screenshots/`.

## Test những gì

- Mở trang chủ, mở trang đăng nhập từ nút trên trang chủ.
- Đăng nhập đúng và đăng nhập bằng tài khoản không tồn tại (hai ca cần tài khoản ở trên).
- Kiểm tra dữ liệu nhập ở trang đăng nhập và đăng ký: 13 ca đọc từ JSON, có ca thường, ca biên và ca lỗi.
- Mua vé nhanh: chọn phim, ngày, suất rồi mở trang đặt vé; đổi phim thì phải chọn lại ngày và suất.
- Danh sách phim, chi tiết phim, lịch chiếu, lọc bắp nước.

Các test không bấm "Tạo tài khoản", không chọn ghế và không đặt vé, để không làm thay đổi dữ liệu trên web thật. Nhóm Mua vé nhanh và WaitTests cần web còn suất chiếu. Lúc viết bài, web có suất đến ngày 03/12/2026, hết suất thì các ca chọn ngày và suất sẽ rớt.

## Vì sao không tải ảnh

Hosting của web thỉnh thoảng bị khựng khi trả file, nên khung test có mấy điểm sau:

- Chỉ chờ HTML và script (`PageLoadStrategy.Eager`), không chờ ảnh và font.
- Mặc định không tải ảnh (`"LoadImages": false`). Khi thử 5 ca Mua vé nhanh và chờ (2 lượt mỗi chế độ), tắt ảnh thì đạt 10/10, bật ảnh chỉ đạt 4/10 vì danh sách phim về quá chậm. Các ca hiện tại không kiểm tra ảnh. Muốn xem ảnh thì sửa thành `true`.
- Mở trang quá 30 giây thì mở lại đúng một lần và ghi WARN vào log (`Core/DieuHuong.cs`). Ca test bị rớt không được tự chạy lại.

## Chạy song song

`AssemblyInfo.cs` bật `ParallelScope.Fixtures` với 2 luồng. Lúc đầu dùng 4 luồng nhưng hosting của web chậm, có lần 3 ca bị rớt vì mở trang quá lâu. Lớp `ValidationTests` dùng `InstancePerTestCase` để các ca trong lớp cũng chạy song song. `driver` là field thường, không phải `static`, nên mỗi đối tượng test có trình duyệt riêng.

Thời gian đo trên máy mình ngày 01/12/2026 (26 test: 24 đạt, 2 ca cần tài khoản được bỏ qua):

| Cách chạy | Thời gian |
|---|---|
| Tuần tự | khoảng 290 giây |
| Song song 2 luồng (4 lần chạy) | khoảng 109 đến 146 giây |

Hosting lúc nhanh lúc chậm nên số giây mỗi lần chạy có thể khác.

Phần dùng AI và các lỗi AI mắc phải nằm ở [docs/Y7_su_dung_AI.md](docs/Y7_su_dung_AI.md).

Phần nhánh, Pull Request, xung đột và CI nằm ở [docs/Y8_Y9_git_ci.md](docs/Y8_Y9_git_ci.md).

Báo cáo đầy đủ: [Bao_cao_Assignment_Y1-Y10.docx](Bao_cao_Assignment_Y1-Y10.docx).

## Ảnh

Test Explorer trong Visual Studio (24 đạt, 0 rớt, 2 bỏ qua):

![Test Explorer](screenshots/fpoly_vs_test_explorer.png)

Báo cáo HTML (tổng 27 ca: 24 đạt, 2 bỏ qua vì cần tài khoản, 1 ca `[Explicit]` không chạy):

![Báo cáo HTML](screenshots/fpoly_y6_bao_cao_html.png)

Pull Request từ `test/fpoly-cinema` vào `main`:

![Pull Request](screenshots/fpoly_y8_pr_mo.jpg)

Pull Request đã merge:

![Pull Request đã merge](screenshots/fpoly_y8_pr_da_merge.jpg)

CI xanh, 24 ca đạt và 2 ca bỏ qua:

![CI xanh](screenshots/fpoly_y9_ci_xanh_2_ket_qua.jpg)

CI đỏ khi cố ý sửa sai tiêu đề mong đợi trong test:

![CI đỏ](screenshots/fpoly_y9_ci_do_2_loi.jpg)

Danh sách các lần chạy: xanh, cố ý làm đỏ, rồi sửa cho xanh lại:

![CI xanh, đỏ, xanh lại](screenshots/fpoly_y9_ci_xanh_do_xanh.jpg)

Trang cá nhân GitHub:

![Trang cá nhân](screenshots/fpoly_y10_profile.jpg)
