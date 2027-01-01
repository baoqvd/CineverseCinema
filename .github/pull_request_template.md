## Mô tả thay đổi
<!-- Tóm tắt ngắn gọn thay đổi này giải quyết vấn đề gì hoặc thêm chức năng nào -->

## Loại thay đổi
- [ ] Tính năng mới (`feat`)
- [ ] Sửa lỗi (`fix`)
- [ ] Tái cấu trúc / dọn mã (`refactor`)
- [ ] Tài liệu / quy trình (`docs` / `chore`)

## Tệp / Màn hình chính bị ảnh hưởng
-

## Checklist bắt buộc trước khi merge (theo `AGENTS.md`)
- [ ] `dotnet build CinemaManageProject.slnx -p:UseSharedCompilation=false` đạt **0 Warning(s), 0 Error(s)**
- [ ] `dotnet test CinemaManageProject.slnx` đạt **100% pass** (đã thêm/cập nhật test cho phần sửa)
- [ ] Không đưa `Microsoft.Data.Sqlite` / SQL lên `ViewModels/`; màu trong XAML gọi bằng `{DynamicResource Cinema...Brush}`
- [ ] Nếu sửa cấu trúc bảng trong `CinemaManageDB.sql`, đã tăng `DatabaseHelper.SchemaVersion`
- [ ] Không cài thêm gói NuGet mới khi chưa thống nhất với nhóm
- [ ] Người khác trong nhóm đã đọc và bấm Approve
- [ ] Không commit thư mục/file tạm (`bin/`, `obj/`, `.vs/`)
