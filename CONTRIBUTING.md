# Hướng dẫn Đóng góp & Làm việc Nhóm — CINEVERSE CINEMA

Tài liệu này giúp các thành viên trong nhóm cài đặt nhanh, chia việc song song ít xung đột Git và giữ mã nguồn đồng nhất theo [AGENTS.md](AGENTS.md).

---

## 1. Chuẩn bị môi trường (5 phút)

- **Yêu cầu:** Windows 10/11, **.NET 10 SDK** (`dotnet --version`), Git, IDE khuyên dùng: Visual Studio 2022/2026 hoặc Rider / VS Code.
- **Chạy thử ngay sau khi clone:**

```powershell
dotnet build CinemaManageProject.slnx -p:UseSharedCompilation=false
dotnet test CinemaManageProject.slnx
dotnet run --project CinemaManageProject\CinemaManageProject.csproj
```

---

## 2. Quy trình Git để cả nhóm không ghi đè code nhau

1. **Không commit trực tiếp lên `main`.** Luôn kéo mới nhất và tạo nhánh riêng theo đầu việc:
   - Tính năng mới: `feat/<ten-tinh-nang>` (vd: `feat/profile-password`, `feat/voucher-system`)
   - Sửa lỗi: `fix/<mo-ta-ngan>` (vd: `fix/pos-points-validation`)
   - Tái cấu trúc / tài liệu: `refactor/<...>`, `docs/<...>`
2. **Đặt thông điệp commit theo Conventional Commits:**
   - `feat(orders): add daily revenue bar chart`
   - `fix(pos): allow blank points input as zero`
   - `test(booking): cover ended movie booking guard`
   - `docs(contributing): add team workflow guide`
3. **Mở Pull Request vào `main`:**
   - Điền checklist có sẵn trong mẫu PR.
   - Đợi **GitHub Actions CI** (`.github/workflows/ci.yml`) xanh cả **Build (`0 Warning, 0 Error`)** lẫn **xUnit Tests (`100% pass`)** trước khi merge.
   - Sau khi merge, **xóa nhánh cũ** trên GitHub để giữ danh sách nhánh gọn sạch.

---

## 3. Cách chia việc song song & "Công thức 4 tệp"

Dự án tổ chức theo **4 tầng rõ ràng** để mỗi thành viên làm trọn 1 **lát cắt dọc (vertical slice)** mà ít đụng file của người khác:

```text
Database (.sql) ──▶ Data (*Data.cs) ──▶ ViewModels (*ViewModel.cs) ──▶ Views (*.xaml / .xaml.cs)
                                                                              ▲
                                                                   Themes/Controls.xaml
```

Khi thêm 1 màn hình/chức năng mới (ví dụ *Hồ sơ cá nhân* hoặc *Voucher*), bạn chỉ cần tạo/sửa đúng 4 lớp:
1. **`CinemaManageProject/Data/<Module>Data.cs`**: static method + SQL tham số hóa qua Dapper, giao dịch ghi dùng `conn.BeginTransaction(deferred: false)` (`BEGIN IMMEDIATE`).
2. **`CinemaManageProject/ViewModels/<Role>/<Screen>ViewModel.cs`**: `partial class` kế thừa `ViewModelBase`, dùng `[ObservableProperty]` / `[NotifyPropertyChangedFor]`, **không** `using Microsoft.Data.Sqlite`.
3. **`CinemaManageProject/Views/<Role>/<Screen>View.xaml(.cs)`**: dùng style có sẵn trong `Themes/Controls.xaml` (`CardBorderStyle`, `PrimaryButtonStyle`, `ui:SymbolIcon`, ...), nút bấm dùng `Command`, code-behind chỉ giữ thao tác thuần giao diện.
4. **`CinemaManageProject.Tests/<Module>Tests.cs`**: viết test `xUnit` thuộc `[Collection("CinemaDatabase")]` để tự động khóa hồi quy (regression).

> [!TIP]
> **Giảm xung đột file dùng chung:** Các file dùng chung như `MainViewModel.cs`, `Themes/ScreenTemplates.xaml`, `Themes/Controls.xaml` chỉ nên chỉnh tối giản (thêm đúng 1 nhánh `case` / 1 `DataTemplate` / 1 `Style` mới) trong commit cuối của PR để dễ merge nhất.

---

## 4. Quy tắc làm việc với cơ sở dữ liệu

`cinema.db` không nằm trên Git. App tự tạo tệp này từ `CinemaManageDB.sql` và `SeedData.sql` ở lần mở đầu tiên.

1. Sửa bảng trong `CinemaManageProject/Database/CinemaManageDB.sql`, sửa dữ liệu mẫu trong `SeedData.sql`.
2. Nếu đổi cấu trúc bảng thì tăng `DatabaseHelper.SchemaVersion`, để máy của cả nhóm tự tạo lại dữ liệu.
3. Muốn đưa dữ liệu demo về ban đầu: đóng app rồi chạy `.\scripts\rebuild-db.cmd`.
4. Chạy lại `dotnet test CinemaManageProject.slnx` trước khi commit.

---

## 5. Tài liệu tham khảo nhanh

- **Quy chuẩn kiến trúc & màu sắc bắt buộc:** [AGENTS.md](AGENTS.md)
- **Báo cáo chi tiết từng thư mục & tệp:** [REPORT.md](REPORT.md)
- **Sơ đồ luồng, Use Case & ERD:** [docs/SO_DO_LUONG.md](docs/SO_DO_LUONG.md), [docs/diagrams/use-case.md](docs/diagrams/use-case.md), [docs/diagrams/erd.md](docs/diagrams/erd.md)
