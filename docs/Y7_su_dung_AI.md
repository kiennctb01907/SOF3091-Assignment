# Y7 - Dùng AI trong bài này

Công cụ: Claude Code (model Claude Opus 5.5). AI viết bản nháp test case và code, sau đó từng phần được đối chiếu với trang thật và chạy lại bằng `dotnet test`. Phần dưới chỉ ghi những gì xảy ra khi làm bài.

Không đưa mật khẩu, token hay dữ liệu khách hàng vào prompt. Tài khoản test chỉ nằm trong biến môi trường hoặc GitHub Secrets.

## 1. Sinh test case

Tính năng: khung **Mua vé nhanh** trên trang chủ FPoly Cinema.

Yêu cầu dùng để sinh ca, đủ 4 phần:

> **Vai trò:** Bạn là tester viết test tự động.
>
> **Ngữ cảnh:** Project C# .NET 8, NUnit 3, Selenium 4, theo Page Object Model. Các test kế thừa BaseTest, các Page kế thừa BasePage. Web cần test là https://fpolycinema.runasp.net/, khung Mua vé nhanh có 4 ô Rạp, Phim, Ngày, Suất và nút Mua vé.
>
> **Yêu cầu:** Liệt kê test case gồm ca thường, ca biên và ca lỗi. Không đặt vé thật, không giữ ghế.
>
> **Định dạng:** Bảng gồm số thứ tự, loại ca, các bước và kết quả mong đợi.

Yêu cầu này và danh sách ở mục 2 đều do Claude Code soạn trong lúc làm bài, sau khi AI đã xem qua cấu trúc trang, không phải nội dung chép từ một cuộc chat riêng.

## 2. Bảng GIỮ / BỎ / SỬA

| # | Loại | Ca AI đề xuất và kết quả mong đợi | Chọn | Lý do |
|---|---|---|---|---|
| 1 | Thường | Chọn phim, ngày, suất thì nút Mua vé sáng | GIỮ | Đúng với trang, có test `ChonPhimNgaySuat_NutMuaVeSang` |
| 2 | Thường | Bấm Mua vé thì mở trang đặt vé đúng phim | GIỮ | Có test `MuaVeNhanh_MoTrangDatVeDungPhim`, dừng ở trang đặt vé, không chọn ghế |
| 3 | Thường | Đổi sang "Tất cả rạp" thì phim đã chọn vẫn giữ nguyên | SỬA | Trên trang thật, đổi rạp thì ô phim bị xóa, ngày và suất bị khóa, danh sách tải lại 7 phim. Kết quả mong đợi phải là "phải chọn lại phim". Chưa viết thành test |
| 4 | Biên | Chưa chọn gì thì nút Mua vé bị khóa | GIỮ | Có test `ChuaChonGi_NutMuaVeBiKhoa` |
| 5 | Biên | Mới chọn phim thì ô Suất vẫn bị khóa | GIỮ | Đúng với trang, chưa viết thành test |
| 6 | Biên | Đã chọn đủ rồi đổi phim thì phải chọn lại ngày và suất | GIỮ | Đúng với trang, dùng ca này cho phần sinh code ở mục 3 |
| 7 | Biên | Chọn phim không còn suất thì hiện thông báo hết suất | BỎ | Lúc kiểm tra, cả 7 phim đều có 3 ngày chiếu, không có dữ liệu để chạy. Muốn chạy phải sửa dữ liệu trên web thật |
| 8 | Biên | Chọn ngày trong quá khứ thì báo lỗi | BỎ | Ngày là danh sách chọn sẵn, người dùng không gõ ngày được. Lúc kiểm tra, ngày sớm nhất là ngày hiện tại |
| 9 | Lỗi | Nhập `' OR 1=1 --` vào ô phim thì bị chặn | BỎ | Ô phim là thẻ `<select>`, không gõ chữ vào được |
| 10 | Lỗi | Chưa đăng nhập mà bấm Mua vé thì bị chuyển sang trang đăng nhập | SỬA | Sai với trang: chưa đăng nhập vẫn xem được trang đặt vé. Đã gộp vào ca 2. Chưa kiểm tra bước chọn ghế hay thanh toán có bắt đăng nhập không |
| 11 | Lỗi | Mất mạng lúc tải phim thì hiện nút "thử lại" | BỎ | Trong HTML có nút này nhưng framework chưa có phần giả lập mất mạng, và chưa kiểm tra lúc nào nút hiện ra |
| 12 | Lỗi | Chọn suất đã hết ghế thì không mua được | BỎ | Phải giữ hoặc mua hết ghế trên web thật mới tạo được tình huống này |

Tổng cộng: giữ 5, sửa 2, bỏ 5.

## 3. AI sinh một test method

Chọn ca số 6. Quy ước đưa ra: kế thừa `BaseTest`, dùng lại `HomePage`, locator để private trong Page, chờ bằng `WebDriverWait`, không tự tạo driver, không dùng `Thread.Sleep`.

Code nằm ở `HomePage.ChonPhimThuHai()`, `HomePage.OSuatBiKhoa()` và test `DoiPhimSauKhiChonDu_PhaiChonLaiNgaySuat` trong `QuickBuyTests.cs`.

Checklist 6 điểm:

| Điểm | Đã kiểm gì |
|---|---|
| Locator thật | `#qb-movie`, `#qb-time`, `[data-qb='go']` đều có trong HTML của trang chủ |
| Assert đúng nghiệp vụ | Đã thử trên trang: đổi phim thì ô Suất bị khóa và nút Mua vé bị khóa |
| Dùng wait | Các bước chọn đều chờ ô có dữ liệu; sau khi đổi phim thì chờ nút Mua vé bị khóa lại |
| Đúng chuẩn khung | Test kế thừa `BaseTest`, không tạo driver, không chứa locator |
| Không thừa | Chỉ thêm 2 hàm mà test này cần dùng |
| Hiểu từng dòng | **Nhóm tự đọc lại và đánh dấu trước khi nộp** |

## 4. AI làm sai và cách phát hiện

### Lỗi 1: chờ sai điều kiện ở trang đăng nhập

AI thử trang đăng ký trước: gõ số điện thoại rồi rời ô thì trang đặt thuộc tính `aria-invalid`. AI suy ra trang đăng nhập cũng vậy và viết:

```csharp
Nhap(oEmail, email);
Bam(nutDangNhap);
ChoKiemTraXong(oEmail);     // chờ aria-invalid
ChoKiemTraXong(oMatKhau);   // chờ aria-invalid
```

**Kết quả:** ở lần chạy đầu tiên, cả 5 ca đăng nhập trong `login-validation.json` đều rớt vì `WebDriverTimeoutException: Timed out after 15 seconds`. Stack trace chỉ vào `BasePage.ChoKiemTraXong`.

**Cách phát hiện:** chạy `dotnet test`, đọc stack trace rồi xem ảnh tự chụp lúc rớt. Trong ảnh cả hai thông báo lỗi đã hiện đúng, vậy trang không sai mà điều kiện chờ sai.

**Vì sao sai:** trang dùng jquery-validate 1.21.0. Đọc mã thư viện thì `aria-invalid` chỉ được đặt khi kiểm tra từng ô (lúc rời ô). Khi bấm nút gửi, thư viện kiểm tra cả form và không đặt thuộc tính này. Gọi thử hàm kiểm tra form trên trang đăng nhập thì kết quả là `false`, hai thông báo đều hiện, còn `aria-invalid` vẫn trống. Trang đăng nhập cũng có gắn bộ kiểm tra chặn việc gửi form.

**Cách sửa:** chờ thông báo của ô mật khẩu, vì cả form được kiểm tra cùng lúc:

```csharp
wait.Until(d => d.FindElement(loiMatKhau).Text.Trim().Length > 0);
```

Sau khi sửa, chạy lại 25 test: 23 đạt, 0 rớt, 2 bỏ qua vì chưa đặt tài khoản test.

Minh chứng:
- Trước khi sửa: `evidence/fpoly/y7_debug_truoc.txt` (chạy lại một ca với đúng điều kiện chờ cũ để lưu log) và ảnh `screenshots/fpoly_y7_truoc_khi_sua_trang_web.png` (từ lần chạy đầu tiên).
- Sau khi sửa: `evidence/fpoly/y7_debug_sau.txt`.

### Lỗi 2: sửa lỗi mở trang chậm nhưng làm rớt ca khác

Có một lần chạy toàn bộ bị rớt 3 ca vì lệnh mở trang không trả lời trong 60 giây (`evidence/fpoly/y3_lan_do_truoc_khi_sua.txt`). AI đề xuất `PageLoadStrategy.Eager` để không chờ ảnh và font, cùng với giảm số luồng và mở lại trang một lần. Lúc đó AI chưa kiểm tra xem khung Mua vé nhanh có bị ảnh hưởng không.

**Kết quả:** lần chạy tiếp theo không còn ca nào mở trang quá lâu, nhưng 4 ca cần danh sách phim đều rớt (`evidence/fpoly/y3_lan_do_mua_ve_nhanh.txt`).

**Cách phát hiện:** cả 4 ca rớt ở cùng một chỗ. Ảnh chụp lúc rớt của ca đầu tiên cho thấy ô Phim vẫn ghi "Đang tải…". AI đoán tiếp là khung này chỉ tải phim sau khi trang tải xong hết, nhưng đọc `quick-buy.js` thì thấy đoán sai: script gọi `/quick-buy` ngay khi được nạp.

**Kiểm chứng:** chạy 5 ca (4 ca trên và một ca không cần danh sách phim), đổi qua lại giữa tắt ảnh và bật ảnh, mỗi chế độ 2 lượt. Tắt ảnh đạt 10/10, bật ảnh chỉ đạt 4/10 (`evidence/fpoly/y3_so_sanh_tat_bat_anh.txt`). Kết quả phù hợp với việc tải ảnh làm yêu cầu `/quick-buy` bị chậm. Chưa đo riêng hàng đợi kết nối của Chrome.

**Cách sửa:** tắt tải ảnh (`LoadImages: false`) và tăng thời gian chờ tối đa từ 15 lên 30 giây.

### Lỗi 3: đoán sai đường dẫn đăng nhập

AI đoán trang đăng nhập nằm ở `/Account/Login`, `/account/login`, `/dang-nhap` hoặc `/Identity/Account/Login` (đường dẫn hay gặp trong các web ASP.NET). Mở thử thì cả 4 đều trả về 404. Đường dẫn thật là `/Login/Login`, lấy từ nút Đăng nhập trên trang chủ.
