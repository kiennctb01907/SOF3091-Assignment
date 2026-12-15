# SOF3091 Assignment - Test tự động cho FPoly Cinema

[![tests](https://github.com/kiennctb01907/SOF3091-Assignment/actions/workflows/tests.yml/badge.svg)](https://github.com/kiennctb01907/SOF3091-Assignment/actions/workflows/tests.yml)

Bài assignment môn Kiểm thử nâng cao cùng AI (.NET). Bộ test tự động cho web đặt vé xem phim https://fpolycinema.runasp.net/, viết bằng C#, NUnit và Selenium theo Page Object Model, gồm 71 ca chạy trên web thật, 10 ca đăng nhập đọc tài khoản từ SQL Server chỉ chạy trên localhost và 1 ca cố ý không chờ, chạy tự động trên GitHub Actions.

## Bài toán

Test chạy xong báo Pass nhưng không rõ Pass cái gì thì chưa nói được web có chất lượng hay không. Bộ test này kiểm tra web FPoly Cinema theo hai hướng:

- **Chất lượng**: mỗi chức năng cho kết quả đúng, ví dụ đăng nhập đúng thì vào đúng trang theo vai trò, nhập sai số điện thoại thì báo đúng thông báo lỗi.
- **Quy trình**: người dùng đi đúng các bước thì web cho đi tiếp (luồng Positive), làm sai hoặc thiếu bước thì web phải chặn lại (luồng Negative). Ví dụ chưa chọn đủ phim, ngày, suất thì nút Mua vé phải bị khóa.

Mỗi ca có kết quả mong đợi viết trước trong [kịch bản kiểm thử](docs/KichBanKiemThu.md). Chạy xong, báo cáo ghi kết quả thực tế đọc được trên web bên cạnh kết quả mong đợi, nên ca rớt nào cũng biết rớt ở đâu. Khi soạn ca đã tìm ra một điểm cần báo lại cho web (ca `TC_REG_013`, xem phần Test những gì).

## Dùng gì

- .NET 8, C#
- NUnit 3.14
- Selenium WebDriver + Selenium.Support 4.52 (Selenium Manager tự tải driver nên không cần cài tay)
- Mô hình Page Object Model (POM)
- Data-Driven: `TestCaseSource` nạp dữ liệu test từ các file JSON trong `FirstTests/Data` và từ bảng `Account` trong SQL Server
- ClosedXML để xuất Excel, Microsoft.Data.SqlClient để đọc SQL Server
- Microsoft.Extensions.Configuration để đọc `appsettings.json`
- Trình duyệt: Google Chrome chạy toàn bộ bộ test. Trên CI có thêm job chạy nhóm Smoke bằng Firefox. Edge chỉ mới chạy thử ở phần Y5, lúc bài còn test trên saucedemo.
- GitHub, GitHub Actions, Visual Studio, Git

## AI đã sử dụng

- Claude Code: viết bản nháp code, đề xuất test case và soạn tài liệu.

Mọi ca và locator do AI đưa ra đều được mở trang thật để đối chiếu và chạy lại bằng `dotnet test` trước khi giữ. Prompt, bảng giữ/bỏ/sửa và các lần AI sai nằm ở [docs/Y7_su_dung_AI.md](docs/Y7_su_dung_AI.md).

## Cấu trúc

```
SOF3091-Assignment/
├── .github/workflows/tests.yml   chạy test khi push và khi có Pull Request vào main (Chrome, thêm Smoke trên Firefox)
├── FirstTests/
│   ├── AssemblyInfo.cs   bật chạy song song
│   ├── Config/           appsettings.json, appsettings.localhost.json, TestConfig, ConfigReader
│   ├── Core/             BaseTest (mở/đóng trình duyệt, ghi log), DriverFactory, DieuHuong (mở trang), CheDoXem (xem chậm)
│   ├── Data/             dataInput: AccountData (đọc bảng Account), KichBan, kich-ban.json, các file JSON, TestData
│   ├── Pages/            BasePage, TrangChung (phần chung của mọi trang) và Page của từng trang
│   ├── Tests/            FirstTest, LoginTests, DangNhapCsdlTests, ValidationTests, NavigationTests, QuickBuyTests, MovieTests, WaitTests
│   ├── Utilities/        Log, ScreenshotHelper, KetQuaTest, BaoCaoExcel, BieuDoExcel, BaoCaoHtml (dataOutput)
│   └── XuatBaoCao.cs     tự xuất Excel, HTML, PNG, PDF sau khi chạy xong
├── docs/
│   ├── KichBanKiemThu.md  kịch bản kiểm thử, chia luồng Positive và Negative
│   ├── Y7_su_dung_AI.md   prompt, bảng giữ/bỏ/sửa, lỗi của AI
│   └── Y8_Y9_git_ci.md    nhánh, xung đột, CI xanh và đỏ
├── evidence/fpoly/         output gốc của các lần chạy
├── screenshots/
├── tools/
│   ├── TaoBangAccount.ps1      tạo bảng Account trong CSDL test
│   ├── ChayTestLocalhost.ps1   mở web trên localhost, chạy test, tắt web
│   └── XuatExcel.ps1           chuyển file .trx sang Excel (không bắt buộc)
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

Chạy xong, báo cáo HTML tự mở (trên Windows). Đây là phần đầu báo cáo của lần chạy toàn bộ trên web thật ngày 15/12/2026: tổng quan, biểu đồ và từng ca có kết quả mong đợi bên cạnh kết quả thực tế.

![Báo cáo HTML lần chạy ngày 15/12/2026](screenshots/fpoly_bao_cao_html_moi.png)

### Đổi trình duyệt và môi trường

Không cần sửa code. Đặt biến môi trường trước khi chạy, trong PowerShell:

```powershell
# chạy trên Edge hoặc Firefox (mặc định là chrome)
$env:TEST_Browser = "edge"

# đọc thêm Config/appsettings.localhost.json, file này chỉ ghi đè BaseUrl sang http://localhost:5199/
$env:TEST_MoiTruong = "localhost"
```

`appsettings.json` là cấu hình mặc định. File `appsettings.<môi trường>.json` chỉ chứa các khóa khác biệt và được đọc sau nên ghi đè lên. Biến `TEST_...` được đọc cuối cùng nên ghi đè tất cả. Trên GitHub Actions, ngoài job chạy toàn bộ bằng Chrome còn có job `firefox-smoke` chạy nhóm Smoke bằng Firefox.

### Xem test chạy chậm

Sửa hai dòng này trong `FirstTests/Config/appsettings.json` rồi Rebuild:

```json
"Headless": false,
"ChamLaiMs": 1000,
```

`ChamLaiMs` là số mili giây dừng trước mỗi thao tác như nhập, bấm hoặc chọn: 500 là nhanh, 1000 là vừa, 2000 là chậm, 0 là tắt. Khi bật, phần tử sắp thao tác được khoanh đỏ, chữ được gõ từng ký tự, mỗi lần chỉ mở một cửa sổ Chrome và cuối mỗi ca dừng thêm hai lần `ChamLaiMs`. Chế độ này tự tắt khi Chrome chạy ẩn.

Chế độ này (`Core/CheDoXem.cs`) chỉ để xem, dùng lệnh `Pause` của Selenium Actions và không dùng `Thread.Sleep`. Việc chờ web tải vẫn dùng `WebDriverWait`. Test dừng trước khi thao tác nên ca cố ý không chờ ở Y3 vẫn rớt. Vì các ca chạy lần lượt và có thời gian dừng, đừng dùng chế độ này để đo thời gian ở Y6.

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

### Tự xuất báo cáo Excel, HTML, ảnh PNG và PDF (dataOutput)

Không cần chạy thêm lệnh nào. Chạy test xong, kể cả khi có ca rớt, chương trình tự tạo 4 file cùng tên `KET_QUA_KIEM_THU_<ngày>_<giờ>` trong thư mục `TestResults`. Chạy bằng `dotnet test` hay Run All trong Test Explorer của Visual Studio đều được.

| File | Nội dung |
|---|---|
| `.xlsx` | Sheet TỔNG QUAN và mỗi module một sheet, đủ 11 cột |
| `.html` | Tổng kết và chi tiết từng ca, mở bằng trình duyệt. Ca rớt có kèm ảnh chụp màn hình |
| `.png` | Ảnh chụp báo cáo HTML, để chèn vào Word hoặc slide. Báo cáo quá dài thì ảnh chỉ lấy 12.000 px đầu |
| `.pdf` | Báo cáo HTML in ra PDF khổ A4 nằm ngang, giữ màu Pass/Fail và ảnh ca rớt. PDF tự chia trang nên không bị cắt như ảnh PNG |

Cả 4 file đều có biểu đồ tròn Pass, Fail, Skip. Trong file HTML, bấm phần màu đỏ thì trang tự lướt xuống ca rớt đầu tiên; bấm mã ca bên cạnh thì tới đúng ca đó.

Chạy xong, báo cáo HTML tự mở trên Windows (trên CI thì không). Không muốn tự mở thì sửa `"MoBaoCao": false` trong `appsettings.json`. Báo cáo có thể hiện email của tài khoản test, kể cả trong ảnh chụp, nên không đăng công khai.

Trong file Excel:

- Sheet **TỔNG QUAN** đếm Pass, Fail, Skip của từng module bằng công thức.
- Mỗi module có một sheet, gồm cột STT và 11 cột: Module, Mã TC, Tên Test Case, Điều kiện tiên quyết, Bước thực hiện, Dữ liệu đầu vào, Kết quả mong đợi, Kết quả thực tế, Loại, Ưu tiên, Kết quả.
- Kết quả thực tế là nội dung test đọc được trên web. Dòng cuối là đối chiếu: khớp hay không khớp kết quả mong đợi; với ca bỏ qua, cột này ghi lý do. Phần so sánh chi tiết của NUnit (`Expected`, `But was`) chỉ có trong Test Explorer và file `.trx`.
- Mật khẩu luôn được ghi là `***`.

Kịch bản của các ca thường nằm ở `FirstTests/Data/kich-ban.json`. Bản dễ đọc, chia luồng Positive và Negative, nằm ở [docs/KichBanKiemThu.md](docs/KichBanKiemThu.md). Ca [Explicit] chỉ có trong Excel khi được chạy riêng.

### Đăng nhập bằng dữ liệu trong SQL Server (dataInput)

Lớp `DangNhapCsdlTests` đọc email, mật khẩu và kết quả mong đợi từ bảng `dbo.Account`, đăng nhập rồi kiểm tra trang mở ra. Mỗi dòng có `KichHoat = 1` là một ca, muốn thêm ca chỉ cần thêm dòng. Các ca này chỉ chạy khi web ở localhost. Nếu `BaseUrl` trỏ tới web thật (cấu hình mặc định), chúng được gộp thành một ca và bỏ qua, nên báo cáo trên web thật có 72 dòng (71 ca và 1 dòng bỏ qua này).

Cần Windows, SQL Server ở `localhost` (đăng nhập bằng tài khoản Windows) và mã nguồn của web FPoly Cinema. Chạy ở thư mục gốc của repo.

1. Tạo bảng `Account` (chỉ cần làm một lần). Script lấy email từ bảng `Users` theo vai trò và hỏi mật khẩu của các tài khoản mẫu, cả hai đều không nằm trong repo. Nếu chưa có CSDL test thì chạy lệnh ở bước 2 một lần trước để web tạo dữ liệu. Lần đó các ca dùng bảng `Account` sẽ báo lỗi. Sau đó chạy lệnh này, rồi chạy lại bước 2:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\TaoBangAccount.ps1
```

2. Mở web, chạy toàn bộ test, xuất báo cáo rồi tắt web. Thay đường dẫn bằng thư mục có file `FPolyCinema.Web.csproj`:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\ChayTestLocalhost.ps1 -Web "D:\FPolyCinema.Web"
```

Chỉ chạy các ca đọc bảng `Account` thì thêm `-Loc "Category=CSDL"`. `-ExecutionPolicy Bypass` chỉ áp dụng cho lần chạy đó.

Bảng `Account` lưu mật khẩu dạng chữ thường để test nhập được, nên chỉ dùng trong CSDL test. Cả hai script chỉ nhận CSDL có chữ `Test` trong tên, mặc định là `FPolyCinema_SeleniumTest`. Nếu đổi tên CSDL thì thêm `-Database` vào cả hai lệnh. Ca của trưởng ca và thu ngân cần chưa mở ca làm, vì khi đó web chuyển tới `/pos/open-shift`.

Nhật ký nằm ở `FirstTests/bin/Debug/net8.0/logs/test-run.log`, ảnh chụp khi test rớt nằm ở `FirstTests/bin/Debug/net8.0/failed-screenshots/`.

## Test những gì

- Mở trang chủ, mở trang đăng nhập từ nút trên trang chủ.
- Đăng nhập đúng và đăng nhập bằng tài khoản không tồn tại (hai ca cần tài khoản ở trên).
- Đăng nhập bằng tài khoản trong bảng `Account` (10 ca, chỉ chạy trên localhost): mỗi vai trò mở đúng trang, sai mật khẩu, email không tồn tại, bỏ trống.
- Kiểm tra dữ liệu nhập ở trang đăng nhập và đăng ký: 35 ca đọc từ JSON (`login-validation.json` 13 ca, `register-validation.json` 22 ca), có ca thường, ca biên và ca lỗi. Thông báo mong đợi lấy từ luật kiểm tra (`data-val-...`) trên form thật.
- Điều hướng: mở thẳng 10 đường dẫn, gồm cả đường dẫn viết hoa và trang không tồn tại (`trang.json`); bấm 8 liên kết ở đầu trang, thanh vị trí trang và cuối trang (`lien-ket.json`); từ trang 404 bấm về trang chính.
- Mua vé nhanh: chọn phim, ngày, suất rồi mở trang đặt vé; đổi phim thì phải chọn lại ngày và suất.
- Danh sách phim (tab Đang chiếu và Sắp chiếu), chi tiết phim, lịch chiếu, lọc bắp nước theo cả 4 nhóm (`nhom-mon.json` 3 nhóm, Combo viết riêng).

Khi soạn ca, có một điểm cần báo lại: ô Họ tên trên trang đăng ký chỉ gõ khoảng trắng thì trình duyệt vẫn cho qua (ca `TC_REG_013`), vì luật `required` của jquery-validate không cắt khoảng trắng. Chưa kiểm tra máy chủ có chặn hay không.

Các test không bấm "Tạo tài khoản", không chọn ghế và không đặt vé, để không làm thay đổi dữ liệu trên web thật. Nhóm Mua vé nhanh và WaitTests cần web còn suất chiếu. Lần chạy ngày 15/12/2026 web vẫn còn suất chiếu. Hết suất thì các ca chọn ngày và suất sẽ rớt, nên trước khi chạy cần mở web kiểm tra lịch chiếu.

## Vì sao không tải ảnh

Hosting của web thỉnh thoảng bị khựng khi trả file, nên khung test có mấy điểm sau:

- Chỉ chờ HTML và script (`PageLoadStrategy.Eager`), không chờ ảnh và font.
- Mặc định không tải ảnh (`"LoadImages": false`). Khi thử 5 ca Mua vé nhanh và chờ (2 lượt mỗi chế độ), tắt ảnh thì đạt 10/10, bật ảnh chỉ đạt 4/10 vì danh sách phim về quá chậm. Các ca hiện tại không kiểm tra ảnh. Muốn xem ảnh thì sửa thành `true`.
- Mở trang quá 30 giây thì mở lại đúng một lần và ghi WARN vào log (`Core/DieuHuong.cs`). Ca test bị rớt không được tự chạy lại.

## Chạy song song

`AssemblyInfo.cs` bật `ParallelScope.Fixtures` với 2 luồng. Lúc đầu dùng 4 luồng nhưng hosting của web chậm, có lần 3 ca bị rớt vì mở trang quá lâu. Lớp `ValidationTests` dùng `InstancePerTestCase` để các ca trong lớp cũng chạy song song. `driver` là field thường, không phải `static`, nên mỗi đối tượng test có trình duyệt riêng.

Thời gian đo trên máy mình ngày 01/12/2026, lúc bộ test còn 26 ca (24 đạt, 2 ca cần tài khoản được bỏ qua):

| Cách chạy | Thời gian |
|---|---|
| Tuần tự | khoảng 290 giây |
| Song song 2 luồng (4 lần chạy) | khoảng 109 đến 146 giây |

Hosting lúc nhanh lúc chậm nên số giây mỗi lần chạy có thể khác. Lần chạy ngày 15/12/2026 với bộ test hiện tại (72 dòng: 69 đạt, 0 rớt, 3 bỏ qua), chạy song song 2 luồng mất khoảng 2 phút 4 giây.

Phần dùng AI và các lỗi AI mắc phải nằm ở [docs/Y7_su_dung_AI.md](docs/Y7_su_dung_AI.md).

Phần nhánh, Pull Request, xung đột và CI nằm ở [docs/Y8_Y9_git_ci.md](docs/Y8_Y9_git_ci.md).

Báo cáo đầy đủ: [Bao_cao_Assignment_Y1-Y10.docx](Bao_cao_Assignment_Y1-Y10.docx).

## Ảnh

Ảnh báo cáo mới nhất nằm ở mục [Cách chạy](#cách-chạy). Các ảnh dưới đây chụp trong quá trình làm bài, có ghi ngày chụp.

Test Explorer trong Visual Studio (chụp ngày 01/12/2026, lúc bộ test còn 26 ca: 24 đạt, 0 rớt, 2 bỏ qua):

![Test Explorer](screenshots/fpoly_vs_test_explorer.png)

Báo cáo HTML (chụp lúc bộ test còn 26 ca: tổng 27 dòng, 24 đạt, 2 bỏ qua vì cần tài khoản, 1 ca `[Explicit]` không chạy):

![Báo cáo HTML](screenshots/fpoly_y6_bao_cao_html.png)

Pull Request từ `test/fpoly-cinema` vào `main`:

![Pull Request](screenshots/fpoly_y8_pr_mo.jpg)

Pull Request đã merge:

![Pull Request đã merge](screenshots/fpoly_y8_pr_da_merge.jpg)

CI xanh, chụp lúc bộ test còn 26 ca (24 ca đạt và 2 ca bỏ qua):

![CI xanh](screenshots/fpoly_y9_ci_xanh_2_ket_qua.jpg)

CI đỏ khi cố ý sửa sai tiêu đề mong đợi trong test:

![CI đỏ](screenshots/fpoly_y9_ci_do_2_loi.jpg)

Danh sách các lần chạy: xanh, cố ý làm đỏ, rồi sửa cho xanh lại:

![CI xanh, đỏ, xanh lại](screenshots/fpoly_y9_ci_xanh_do_xanh.jpg)

Trang cá nhân GitHub (chụp ngày 15/12/2026): README cá nhân có badge CI, ghim repo Assignment và repo Lab:

![Trang cá nhân](screenshots/fpoly_y10_profile_moi.png)
