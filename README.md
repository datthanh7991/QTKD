# QTKD — Phase 2, tuần 05

Nền tảng quản lý khách hàng, hợp đồng và bảng giá. Tuần 06 và 07 tiếp tục trên solution và repository này.

## Công nghệ

.NET SDK 10, ASP.NET Core Web API, EF Core 10.0.4, Npgsql EF Core 10.0.3, PostgreSQL, Swagger. `QTKD.slnx` là định dạng solution XML được .NET 10 hỗ trợ. Không cần tạo lại project.

## 1. Chuẩn bị PostgreSQL

Bật PostgreSQL Server. Trên Windows, nếu service chưa chạy, mở CMD Administrator và chạy `net start postgresql-x64-18`. Kiểm tra `sc query postgresql-x64-18`.

Tạo database mới `qtkd_db` trong pgAdmin (không sử dụng database Course TH3). Máy có port proxy IPv4 có thể kết nối PostgreSQL qua `::1:5432`; máy thông thường có thể sử dụng `127.0.0.1` hoặc host đúng với môi trường. Chọn host phù hợp trong cả pgAdmin và connection string.

## 2. Cấu hình và build

Mở terminal ở thư mục gốc chứa QTKD.slnx. Các lệnh dưới đây dùng PowerShell Windows:

```powershell
# Kiểm tra SDK, Git
 dotnet --version
 git --version
# Đọc manifest trước khi gỡ đánh dấu file tải về (nếu cần)
 Get-Content .config/dotnet-tools.json
 Unblock-File .config/dotnet-tools.json
 dotnet restore
 dotnet tool restore
 dotnet build
```

Cấu hình bí mật, không đưa password vào Git hoặc video. Sử dụng prompt mật khẩu thay vì gõ mật khẩu trực tiếp vào lịch sử lệnh:

```powershell
$pw = Read-Host 'PostgreSQL password' -AsSecureString
$plain = [System.Net.NetworkCredential]::new('', $pw).Password
$escaped = $plain.Replace('"','""')
$cs = 'Host=::1;Port=5432;Database=qtkd_db;Username=postgres;Password="' + $escaped + '"'
$secret = @{ ConnectionStrings = @{ QtkdDb = $cs } } | ConvertTo-Json -Compress
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$secret | dotnet user-secrets set --project src/QTKD.Api
Remove-Variable pw,plain,escaped,cs,secret
$env:ASPNETCORE_ENVIRONMENT = 'Development'
```

Nếu máy không cần IPv6 thì thay `Host=::1` bằng host phù hợp. User Secrets chỉ dùng phát triển local và không được mã hóa; không commit nội dung của nó. Cũng có thể dùng biến môi trường `ConnectionStrings__QtkdDb` trong môi trường khác.

## 3. Migration

Source đã có migration InitialCreate và ModelSnapshot. Không tạo migration InitialCreate lần nữa.

```powershell
dotnet ef --version
dotnet ef migrations list --project src/QTKD.Api
dotnet ef database update --project src/QTKD.Api
dotnet ef migrations list --project src/QTKD.Api
dotnet ef migrations has-pending-model-changes --project src/QTKD.Api
```

Migration `20261128070000_InitialCreate` tạo 4 bảng, 4 PK, 2 FK, index và chèn dữ liệu mẫu qua SQL trong `Up()`. Dữ liệu nằm trong PostgreSQL; gọi migration lại không chèn trùng vì EF theo dõi `__EFMigrationsHistory`. Không rollback hoặc xóa database để thử lại. Nếu báo model mismatch, xem lại model/snapshot trước khi chỉnh; không tắt cảnh báo hoặc xóa DB để bỏ qua.

Mở pgAdmin → qtkd_db → Schemas → public → Tables → Refresh. Chạy từng truy vấn trong `docs/Verify-Database.sql` để xem dữ liệu, PK/FK và lịch sử migration.

## 4. Chạy API

```powershell
dotnet run --project src/QTKD.Api --launch-profile http
```

Mở http://localhost:5085/swagger. Giữ server chạy.

| API | Kết quả trên DB mới |
|---|---|
| GET /api/customers | 200, 2 khách hàng Minh Phát và An Bình |
| GET /api/contracts/1 | 200, HD-2026-018, Draft, CustomerId 1 |
| GET /api/contracts/999 | 404, không có hợp đồng |

ID 1 là dữ liệu dự kiến trên database mới; nếu có dữ liệu khác, tra ID thực trong PostgreSQL.

Mở terminal thứ hai ở thư mục gốc và chạy:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File '.\tests\Test-Week05.ps1'
```

Kỳ vọng 3 PASS / 0 FAIL (chưa chạy thực tế trong môi trường tạo source). Bộ test không ghi/xóa dữ liệu và chỉ kiểm tra tuần 05. Tuần 07 mới viết xUnit. SQL log trên terminal server cho thấy EF Core thực hiện SELECT và JOIN.

## 5. Kiểm tra README ở môi trường độc lập

Nhờ bạn học clone repository vào máy khác, cấu hình PostgreSQL của họ, chạy restore/tool restore/build/database update/run và thử hai endpoint. Không gửi mật khẩu cá nhân. Nếu chưa có máy thứ hai, có thể kiểm tra một bản clone sạch ở môi trường khác hoặc trên máy mình với database riêng `qtkd_readme_test_db` và biến môi trường connection string riêng (không sửa User Secrets chung). Ghi lại ngày, môi trường, kết quả thật và lỗi trong docs/VERIFICATION.md. Kiểm tra này chưa được thực hiện khi tạo gói source.

## 6. Repository và nộp bài

Dùng một Git repository xuyên suốt tuần 05–07. Từ thư mục gốc:

```powershell
git init -b main
git add .
git diff --cached --stat
git commit -m "Week 05: QTKD foundation with PostgreSQL and read APIs"
```

Nếu Git chưa biết tên/email, đặt `git config user.name` và `git config user.email` bằng thông tin bạn muốn dùng. Tạo repository trống trên GitHub, thêm remote `git remote add origin <URL-repository-cua-ban>` (thay cả dấu ngoặc bằng URL thật), `git push -u origin main`. Cấp quyền giảng viên theo yêu cầu. Ghi link repository vào `docs/VERIFICATION.md`, commit và push cập nhật trước khi nộp. Không tạo repo khác tuần 06/07. Source ZIP không bao gồm `.git` hay `bin/obj`.

Xem `docs/ARCHITECTURE.md`, `docs/ARCHITECTURE.svg`, `docs/Verify-Database.sql` và `docs/VERIFICATION.md`. Hướng dẫn demo video để riêng ngoài source.

Moodle yêu cầu `mssv.zip` chứa `source/` và `mssv_th5.mp4` (có tiếng, không quá 5 phút). Upload ZIP lên Drive, cấp quyền, nộp file TXT chứa link. Giữ quyền cả học kỳ.

## Giới hạn

Bản TH5 chưa có ghi/sửa hợp đồng, submit, approval, payment, auth hoặc xUnit. Tham chiếu quy tắc và giả định Phase 1 ở docs/ARCHITECTURE.md. Source, migration được viết và rà soát tĩnh, cần build/chạy trên môi trường thực để xác nhận. Không nộp khi chưa kiểm thử.
