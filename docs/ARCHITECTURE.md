# Kiến trúc QTKD — Tuần 05

## 1. Luồng xử lý

```mermaid
flowchart TD
    A[Swagger / HTTP client] --> B[Controllers]
    B --> C[Services / DTO mapping]
    C --> D[Repositories / EF queries]
    D --> E[QtkdDbContext]
    E --> F[(PostgreSQL qtkd_db)]
```

Controller xử lý HTTP; Service chuyển entity sang DTO và là nơi bổ sung nghiệp vụ tuần 06; Repository thực hiện truy vấn EF Core; DbContext ánh xạ bảng và quan hệ. Program.cs đăng ký DI theo Scoped. Không có List giả lập dữ liệu trả về.

## 2. Mô hình dữ liệu

```mermaid
erDiagram
    CUSTOMER ||--o{ CONTRACT : has
    PRICELIST ||--o{ PRICEITEM : contains
    CUSTOMER {
        int Id PK
        string Name
        string Status
    }
    CONTRACT {
        int Id PK
        string ContractNo UK
        int CustomerId FK
        date StartDate
        date EndDate
        string Status
    }
    PRICELIST {
        int Id PK
        string Name
        date EffectiveDate
    }
    PRICEITEM {
        int Id PK
        int PriceListId FK
        string ServiceCode
        decimal UnitPrice
    }
```

FK sử dụng Restrict để tránh xóa bản ghi cha đang có tham chiếu. Index unique cho ContractNo và cặp PriceListId, ServiceCode là lựa chọn thiết kế demo; cần đối chiếu đặc tả đã xác nhận của Phase 1. PriceItem có Id riêng để dễ cập nhật về sau. DateOnly biểu diễn ngày không có giờ; decimal(18,2) lưu đơn giá. Status lưu chuỗi để giữ giá trị dễ đọc và mở rộng tuần 06.

## 3. Liên hệ với Phase 1 / US03

Tài liệu Week_02_Requirements_Analysis_QTKD.pdf nêu US03 – Submit Contract for Approval và CTR-01–03. Bản tuần 05 chuẩn bị dữ liệu, chưa triển khai quyền người dùng hoặc luồng submit.

| Quy tắc | Yêu cầu nguồn | Kế hoạch tuần 06 |
|---|---|---|
| CTR-01 | Chỉ sửa Draft hoặc Revision Requested | Kiểm tra ở ContractService trước cập nhật |
| CTR-02 | Customer hợp lệ, ngày hiệu lực hợp lệ, thông tin/tệp bắt buộc đầy đủ | Kiểm tra trước khi chuyển trạng thái |
| CTR-03 | Không chuyển Draft thẳng Approved | Submit hợp lệ chuyển PendingApproval |

Luồng tối thiểu định hướng: Draft → PendingApproval. Các chuyển trạng thái khác cần đối chiếu sơ đồ trạng thái Phase 1; không tự thiết kế toàn bộ approval ở tuần 05. AC về quyền, kiểm tra thiếu thông tin, trạng thái, xử lý lặp/đồng thời và workflow cần đối chiếu phạm vi tuần 06, chưa được tuyên bố là đã đáp ứng.

**Giả định và phần cần xác nhận:** chưa có ERD cá nhân/đặc tả dữ liệu đã chốt đầy đủ. Sử dụng trường tối thiểu trong PDF TH Phase 2, mã trạng thái `Active`, `Draft`, dữ liệu giả lập Minh Phát và An Bình; đơn giá, ngày hiệu lực và giới hạn độ dài là dữ liệu/thiết kế demo, không phải quy định chính thức. Chưa biết danh sách tài liệu bắt buộc, quyền và workflow thực tế. Cần đối chiếu đặc tả Phase 1 trước khi triển khai tuần 06, thêm migration nếu cần thay đổi schema. Không tự nhận đây là thiết kế Phase 1 đã được xác nhận.
