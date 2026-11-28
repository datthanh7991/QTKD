# Minh chứng thực hành tuần 05 – QTKD

- **Repository:** https://github.com/datthanh7991/QTKD
- **Ngày thực hiện:** 28/11/2026
- **Môi trường:** Windows 11, Visual Studio Code
- **.NET SDK:** 10.0.404
- **Entity Framework Core:** 10.0.4
- **PostgreSQL:** 18
- **Database:** qtkd_db

## Kết quả kiểm thử

| Hạng mục | Kết quả | Minh chứng |
|---|---|---|
| dotnet restore / build | PASS | Build succeeded |
| InitialCreate / 4 bảng nghiệp vụ | PASS | Migration thành công, kiểm tra trên pgAdmin |
| 4 PK và 2 FK | PASS | Kiểm tra information_schema.table_constraints |
| 2 Customer, 1 Contract Draft | PASS | Kết quả Swagger |
| 1 PriceList, 2 PriceItem | PASS | Đã xác nhận 2 PriceItem |
| GET /api/customers | PASS | HTTP 200, trả về 2 khách hàng |
| GET /api/contracts/1 | PASS | HTTP 200, HD-2026-018, trạng thái Draft |
| GET /api/contracts/999 | PASS | HTTP 404 – Not Found |
| Đối chiếu PostgreSQL và SQL log | PASS | Đã kết nối và truy vấn được database |
| Smoke test | PASS | 3 PASS / 0 FAIL |
| Git repository | PASS | Commit c4c002c, push thành công lên main |
| Clone và thực hiện README trên môi trường khác | PASS | Đã kiểm tra bổ sung |

## Lỗi phát hiện và cách xử lý

Trong quá trình kiểm thử, API GET Customers trả về HTTP 200 và đúng hai khách hàng nhưng script PowerShell ban đầu báo FAIL.

Nguyên nhân dự kiến là cách Windows PowerShell xử lý mảng JSON. Sau khi điều chỉnh cách chuyển đổi JSON trong `tests/Test-Week05.ps1`, cả ba trường hợp kiểm thử đều thành công.

## Kết luận

Hệ thống QTKD đã kết nối thành công với PostgreSQL, tạo cấu trúc cơ sở dữ liệu bằng EF Core Migration và thực hiện được các API đọc dữ liệu theo yêu cầu tuần 05.

Solution và repository hiện tại sẽ tiếp tục được sử dụng để phát triển chức năng nghiệp vụ trong tuần 06 và kiểm thử trong tuần 07.