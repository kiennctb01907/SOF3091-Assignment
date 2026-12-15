# Kịch bản kiểm thử - FPoly Cinema

Web được test: https://fpolycinema.runasp.net/ (và bản chạy trên localhost cho các ca đọc SQL Server).

Các ca được chia theo hai luồng:

- **Luồng Positive**: dữ liệu hợp lệ hoặc người dùng làm đúng các bước. Web phải chấp nhận và đi tiếp đúng quy trình (mở đúng trang, nút bấm được, không báo lỗi).
- **Luồng Negative**: dữ liệu sai, thiếu bước hoặc đường dẫn không có. Web phải chặn lại hoặc báo lỗi đúng nội dung, không được đi tiếp.

Trong code, mỗi ca còn có thêm loại Thường / Biên / Lỗi (cột `LoaiCa` trong file JSON). Ca biên có thể thuộc luồng nào tùy kết quả mong đợi: ví dụ số điện thoại 9 số là biên nhưng hợp lệ nên thuộc Positive, 8 số là biên nhưng bị chặn nên thuộc Negative.

Dữ liệu của từng ca nằm trong `FirstTests/Data/`: `kich-ban.json`, `login-validation.json`, `register-validation.json`, `trang.json`, `lien-ket.json`, `nhom-mon.json`. Các ca đăng nhập theo vai trò nằm trong bảng `dbo.Account` (tạo bằng `tools/TaoBangAccount.sql`).

## Tổng số ca

| | Positive | Negative | Tổng |
|---|---|---|---|
| Chạy trên web thật (Run All) | 47 | 24 | 71 |
| Đăng nhập đọc từ bảng Account (chỉ localhost) | 6 | 4 | 10 |
| Ca cố ý không chờ (chỉ chạy riêng) | | 1 | 1 |
| **Cộng** | **53** | **29** | **82** |

Trên web thật, 10 ca đọc bảng Account được gộp thành 1 dòng và bỏ qua (Skipped), nên báo cáo có 72 dòng. Hai ca TC_AUTH_102 và TC_AUTH_103 cần tài khoản test trong biến môi trường; chưa đặt thì bỏ qua.

---

## 1. Luồng Positive

### 1.1. Trang chủ và đăng nhập

| Mã TC | Kịch bản | Dữ liệu vào | Kết quả mong đợi |
|---|---|---|---|
| TC_HOME_001 | Mở trang chủ | URL `/` | Tiêu đề: Trang chủ · FPoly Cinema |
| TC_AUTH_101 | Bấm Đăng nhập trên trang chủ | Không có | Có form đăng nhập, tiêu đề: Đăng nhập · FPoly Cinema |
| TC_AUTH_102 | Đăng nhập bằng tài khoản test | Email, mật khẩu từ biến môi trường | Rời trang đăng nhập |

### 1.2. Đăng nhập theo vai trò (bảng Account, chỉ localhost)

| Mã TC | Kịch bản | Kết quả mong đợi |
|---|---|---|
| TC_AUTH_001 | Quản lý đăng nhập | Vào `/admin`, tiêu đề: Bảng điều khiển · FPoly Cinema |
| TC_AUTH_002 | Trưởng ca đăng nhập (chưa mở ca) | Vào `/pos/open-shift`, tiêu đề: Mở ca · FPoly Cinema |
| TC_AUTH_003 | Thu ngân đăng nhập (chưa mở ca) | Vào `/pos/open-shift` |
| TC_AUTH_004 | Soát vé đăng nhập | Vào `/pos/gate-inspector`, tiêu đề: Máy soát vé · FPoly Cinema |
| TC_AUTH_005 | Khách hàng đăng nhập | Về trang chủ |
| TC_AUTH_006 | Khách hàng thứ hai đăng nhập | Về trang chủ |

### 1.3. Mua vé nhanh

| Mã TC | Kịch bản | Dữ liệu vào | Kết quả mong đợi |
|---|---|---|---|
| TC_BUY_002 | Chọn đủ phim, ngày, suất | Phim, ngày, suất đầu tiên | Nút Mua vé bấm được |
| TC_BUY_004 | Chọn đủ rồi bấm Mua vé (không chọn ghế) | Phim, ngày, suất đầu tiên | Mở trang đặt vé đúng tên phim đã chọn |
| TC_BUY_005 | Chọn phim, chờ ô Ngày tải xong rồi chọn ngày | Phim, ngày đầu tiên | Chọn được ngày, dạng dd/MM |

### 1.4. Phim, lịch chiếu, bắp nước

| Mã TC | Kịch bản | Kết quả mong đợi |
|---|---|---|
| TC_MOVIE_001 | Mở phim đầu tiên trong danh sách | Trang chi tiết đúng tên phim |
| TC_MOVIE_002 | Đếm phim ở tab Đang chiếu | Số phim bằng số ghi trên tab |
| TC_MOVIE_003 | Lịch chiếu: bấm ngày thứ hai | Có 7 ngày, ngày vừa bấm được đánh dấu |
| TC_MOVIE_004 | Đếm phim ở tab Sắp chiếu | Số phim bằng số ghi trên tab (có thể là 0) |
| TC_MENU_001 | Lọc nhóm Combo | Ít món hơn lúc đầu, giá nào cũng có ₫ |
| TC_MENU_002 | Lọc nhóm Bắp rang | Nhóm được đánh dấu, ít món hơn lúc đầu, giá có ₫ |
| TC_MENU_003 | Lọc nhóm Đồ ăn vặt | Nhóm được đánh dấu, ít món hơn lúc đầu, giá có ₫ |
| TC_MENU_004 | Lọc nhóm Nước uống | Nhóm được đánh dấu, ít món hơn lúc đầu, giá có ₫ |

### 1.5. Điều hướng: mở thẳng đường dẫn

| Mã TC | Đường dẫn | Kết quả mong đợi |
|---|---|---|
| TC_NAV_001 | `/movies` | Tiêu đề: Phim · FPoly Cinema |
| TC_NAV_002 | `/showtimes` | Tiêu đề: Lịch chiếu · FPoly Cinema |
| TC_NAV_003 | `/menu` | Tiêu đề: Bắp nước · FPoly Cinema |
| TC_NAV_004 | `/Login/Login` | Tiêu đề: Đăng nhập · FPoly Cinema |
| TC_NAV_005 | `/Login/Register` | Tiêu đề: Đăng ký thành viên · FPoly Cinema |
| TC_NAV_006 | `/policies/terms` | Tiêu đề: Điều khoản sử dụng · FPoly Cinema |
| TC_NAV_007 | `/policies/cancellation` | Tiêu đề: Chính sách hủy vé · FPoly Cinema |
| TC_NAV_008 | `/MOVIES` (viết hoa, ca biên) | Vẫn mở đúng trang Phim |

### 1.6. Điều hướng: bấm liên kết

| Mã TC | Liên kết | Kết quả mong đợi |
|---|---|---|
| TC_NAV_101 | Đầu trang: Phim | Tới `/movies` |
| TC_NAV_102 | Đầu trang: Lịch chiếu | Tới `/showtimes` |
| TC_NAV_103 | Đầu trang: Bắp nước | Tới `/menu` |
| TC_NAV_104 | Đầu trang: Đăng ký | Tới `/Login/Register` |
| TC_NAV_105 | Logo (từ trang Bắp nước) | Về trang chủ |
| TC_NAV_106 | Thanh vị trí trang: Trang chủ | Về trang chủ |
| TC_NAV_107 | Cuối trang: Điều khoản sử dụng | Tới `/policies/terms` |
| TC_NAV_108 | Cuối trang: Chính sách hủy vé | Tới `/policies/cancellation` |

### 1.7. Form đăng nhập: email hợp lệ được chấp nhận

Bước: mở `/Login/Login`, nhập email, bỏ trống mật khẩu, bấm Đăng nhập. Mong đợi: ô email không báo lỗi (chỉ báo thiếu mật khẩu).

| Mã TC | Email | Loại |
|---|---|---|
| TC_AUTH_201 | `khachhang@example.com` | Thường |
| TC_AUTH_202 | `a@b.vn` | Biên |
| TC_AUTH_206 | `TEN.SV@FPT.EDU.VN` | Thường |
| TC_AUTH_207 | `ten+phim@gmail.com` | Thường |
| TC_AUTH_208 | `sv@student.fpt.edu.vn` | Thường |
| TC_AUTH_209 | `a@b` (không có đuôi tên miền) | Biên |

### 1.8. Form đăng ký: dữ liệu hợp lệ được chấp nhận

Bước: mở `/Login/Register`, nhập một ô rồi rời ô (không bấm Tạo tài khoản). Mong đợi: ô đó không báo lỗi.

| Mã TC | Ô | Giá trị | Loại |
|---|---|---|---|
| TC_REG_001 | Số điện thoại | `0901234567` | Thường |
| TC_REG_003 | Số điện thoại | `123456789` (9 số, cận dưới) | Biên |
| TC_REG_004 | Số điện thoại | `12345678901` (11 số, cận trên) | Biên |
| TC_REG_017 | Số điện thoại | `+84901234567` | Thường |
| TC_REG_018 | Số điện thoại | `+8490123456` | Biên |
| TC_REG_002 | Họ tên | `Nguyen Van Test` | Thường |
| TC_REG_010 | Họ tên | `Nguyễn Văn An` | Thường |
| TC_REG_011 | Họ tên | `A` (1 ký tự) | Biên |
| TC_REG_012 | Họ tên | 150 ký tự (đúng độ dài tối đa) | Biên |
| TC_REG_013 | Họ tên | chỉ gõ khoảng trắng | Biên |
| TC_REG_014 | Email | `ten@gmail.com` | Thường |

Ghi chú TC_REG_013: trình duyệt cho qua ô Họ tên chỉ có khoảng trắng, vì luật `required` của jquery-validate không cắt khoảng trắng. Test ghi đúng hành vi hiện tại của web; đây là điểm cần báo lại cho người làm web. Chưa kiểm tra máy chủ có chặn hay không.

---

## 2. Luồng Negative

### 2.1. Đăng nhập sai

| Mã TC | Kịch bản | Dữ liệu vào | Kết quả mong đợi |
|---|---|---|---|
| TC_AUTH_103 | Đăng nhập bằng tài khoản không tồn tại | Email, mật khẩu ngẫu nhiên | Ở lại trang đăng nhập |
| TC_AUTH_007 | Sai mật khẩu (localhost) | Email đúng, mật khẩu sai | Ở lại, báo "Email hoặc mật khẩu chưa đúng." |
| TC_AUTH_008 | Email không tồn tại (localhost) | `khong-ton-tai@example.com` | Ở lại, báo "Email hoặc mật khẩu chưa đúng." |
| TC_AUTH_009 | Bỏ trống mật khẩu (localhost) | Email đúng, mật khẩu trống | Báo "Bạn chưa nhập mật khẩu." |
| TC_AUTH_010 | Bỏ trống email (localhost) | Email trống | Báo "Bạn chưa nhập email." |

### 2.2. Form đăng nhập: email sai bị chặn

Bước như mục 1.7. Mong đợi: ô email báo đúng thông báo lỗi.

| Mã TC | Email | Thông báo mong đợi |
|---|---|---|
| TC_AUTH_203 | (bỏ trống) | Bạn chưa nhập email. |
| TC_AUTH_204 | `khachhang` (thiếu @) | Email chưa đúng định dạng, ví dụ ten@gmail.com. |
| TC_AUTH_205 | `khachhang@` (thiếu tên miền) | như trên |
| TC_AUTH_210 | `ten@@gmail.com` | như trên |
| TC_AUTH_211 | `ten sv@gmail.com` (có khoảng trắng) | như trên |
| TC_AUTH_212 | `@gmail.com` (thiếu phần tên) | như trên |
| TC_AUTH_213 | `ten@gmail..com` | như trên |

### 2.3. Form đăng ký: dữ liệu sai bị chặn

Bước như mục 1.8. Mong đợi: ô đó báo đúng thông báo lỗi.

| Mã TC | Ô | Giá trị | Thông báo mong đợi |
|---|---|---|---|
| TC_REG_005 | Số điện thoại | `12345678` (8 số) | Số điện thoại gồm 9–11 chữ số, ví dụ 0901234567. |
| TC_REG_006 | Số điện thoại | `123456789012` (12 số) | như trên |
| TC_REG_007 | Số điện thoại | `09012abc67` | như trên |
| TC_REG_019 | Số điện thoại | `+849012345678` | như trên |
| TC_REG_020 | Số điện thoại | `090 123 4567` | như trên |
| TC_REG_021 | Số điện thoại | `090-123-4567` | như trên |
| TC_REG_022 | Số điện thoại | `84+901234567` | như trên |
| TC_REG_023 | Số điện thoại | `０９０１２３４５６７` (chữ số toàn khoản) | như trên |
| TC_REG_008 | Email | `khachhang@` | Email chưa đúng định dạng, ví dụ ten@gmail.com. |
| TC_REG_015 | Email | `tengmail.com` | như trên |
| TC_REG_016 | Email | `ten@@gmail.com` | như trên |

### 2.4. Mua vé nhanh: chưa đủ điều kiện thì không cho mua

| Mã TC | Kịch bản | Kết quả mong đợi |
|---|---|---|
| TC_BUY_001 | Chưa chọn gì | Nút Mua vé bị khóa |
| TC_BUY_003 | Chọn đủ rồi đổi sang phim khác | Ô Suất và nút Mua vé bị khóa lại, phải chọn lại |
| TC_BUY_006 | Đếm ngày ngay sau khi chọn phim, không chờ (`[Explicit]`, chạy riêng) | Cố ý rớt: đếm được 0 ngày, chứng minh phải dùng chờ tường minh |

### 2.5. Đường dẫn không tồn tại

| Mã TC | Kịch bản | Kết quả mong đợi |
|---|---|---|
| TC_NAV_009 | Mở `/khong-co-trang-nay` | Trang 404, tiêu đề: Không tìm thấy trang · FPoly Cinema |
| TC_NAV_010 | Mở `/movies/999999` | Tiêu đề: Không tìm thấy · FPoly Cinema |
| TC_NAV_201 | Từ trang 404 bấm Về trang chính | Về trang chủ |

---

## Những gì không test

Để không làm thay đổi dữ liệu trên web thật, các test không bấm Tạo tài khoản, không chọn ghế và không đặt vé.
