# Y8, Y9 - Git, Pull Request và CI

## Nhánh và Pull Request

- Nhánh tính năng: `test/fpoly-cinema`, tách ra từ `main` sau khi `git pull`.
- Pull Request vào `main`: https://github.com/kiennctb01907/SOF3091-Assignment/pull/1
- Commit cố ý làm sai được làm trên nhánh tính năng, không push thẳng lên `main`. Sau khi merge bằng `--no-ff`, commit này vẫn có trong lịch sử, nhưng code cuối cùng của `main` là bản đã sửa.
- PR đã merge, commit merge là `c6e1f5c`. Nút merge trên web sẽ ghi email cá nhân vào repo công khai, nên nhánh được merge bằng `git merge --no-ff` trên máy rồi push. GitHub vẫn ghi nhận PR là Merged.

## Xung đột khi gộp nhánh

Hai nhánh cùng sửa một dòng mô tả ở đầu README:

| Nhánh | Nội dung thêm vào |
|---|---|
| `docs/mo-ta-readme` (`7a667ce`) | chạy tự động trên GitHub Actions |
| `test/fpoly-cinema` (`e155d46`) | gồm 26 ca chạy mặc định và 1 ca cố ý không chờ |

Khi chạy `git merge --no-ff docs/mo-ta-readme`, Git báo `CONFLICT (content): Merge conflict in README.md` vì hai nhánh sửa cùng một dòng.

Cách xử lý: mở README, giữ ý của cả hai bên, xóa hết các dấu `<<<<<<<`, `=======`, `>>>>>>>`, rồi `git add` và commit (`c5b8323`). Xung đột này được tạo ra để thực hành. Hai nhánh chỉ khác nhau ở README, không khác ở code.

Log đầy đủ: [evidence/fpoly/y8_xung_dot.txt](../evidence/fpoly/y8_xung_dot.txt)

## CI với GitHub Actions

File [.github/workflows/tests.yml](../.github/workflows/tests.yml) chạy khi push và khi có Pull Request vào `main`. Các bước: lấy code, cài .NET 8, build, chạy test bằng Chrome headless rồi lưu báo cáo `.trx`. Máy chạy là `ubuntu-latest`.

| Lần | Commit | Chạy do | Kết quả |
|---|---|---|---|
| #1 | `aa45ec5` | push | Xanh: 24 đạt, 0 rớt, 2 bỏ qua |
| #2 | `aa45ec5` | Pull Request | Xanh |
| #3 | `52b0c69` | push | **Đỏ** (cố ý): 23 đạt, 1 rớt, 2 bỏ qua |
| #4 | `52b0c69` | Pull Request | **Đỏ**, cùng commit cố ý sai |
| #5 | `c9998a0` | push | Xanh lại sau khi sửa |
| #6 | `c9998a0` | Pull Request | Xanh lại sau khi sửa |
| #7 | `86de050` | push | Xanh, sau khi xử lý xung đột |
| #8 | `7a667ce` | push `docs/mo-ta-readme` | Xanh |
| #9 | `86de050` | Pull Request | Xanh, trước khi merge |
| #10 | `c6e1f5c` | push lên `main` | Xanh, sau khi merge |

Hai ca bỏ qua là hai ca đăng nhập cần tài khoản test, vì trên GitHub chưa đặt secret.

### Lần chạy đỏ

Trong `FirstTest.cs`, tiêu đề mong đợi được cố ý đổi dấu `·` thành `-`. Ở lần #3, CI báo:

```
Failed MoTrangChu_TieuDeLaFPolyCinema
  String lengths are both 24. Strings differ at index 10.
  Expected: "Trang chủ - FPoly Cinema"
  But was:  "Trang chủ · FPoly Cinema"
```

**Nguyên nhân:** giá trị mong đợi trong test bị sai, web không bị lỗi. Hai chuỗi dài bằng nhau (24 ký tự), chỉ khác ký tự ở vị trí 10 (tính từ 0). Ở lần này chỉ có 1 ca rớt.

**Cách sửa:** trả lại dấu `·` ở commit `c9998a0`. Sau khi sửa, code trong `FirstTests` giống hệt commit `aa45ec5`, là bản đã chạy xanh ở lần #1 và #2.
