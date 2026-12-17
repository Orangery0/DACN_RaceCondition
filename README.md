# DACN_RaceCondition — Nghiên cứu, Khai thác & Phòng chống Lỗ hổng Race Condition (CWE-362)

## Báo cáo tổng kết đồ án — 17/12/2026

* **Tài liệu:** Xem báo cáo chi tiết tại `BAO_CAO_DO_AN_RACE_CONDITION.docx` và `BAO_CAO_DO_AN_RACE_CONDITION.md`.
* **Nội dung chính:** Phân tích lỗ hổng logic nghiệp vụ **Race Condition (CWE-362)** thông qua khoảng trễ kiểm tra – sử dụng (**TOCTOU**) và hiện tượng mất mát cập nhật dữ liệu (**Lost Update**) trên hệ thống Web API giao dịch ngân hàng.
* **Kết quả thực nghiệm:** So sánh định lượng giữa 3 cơ chế phòng thủ:
  * **Cổng lỗi (`/api/Banking/transfer-vulnerable`):** Bị khai thác thành công khi bắn đồng thời, gây lệch tổng quỹ hệ thống.
  * **Cổng OCC thuần túy (`/api/Banking/transfer`):** Chặn triệt để ghi đè bằng `RowVersion`, bảo toàn quỹ (`0 VNĐ` sai lệch) nhưng trả nhiều mã `HTTP 409 Conflict` khi tải cao.
  * **Cổng tối ưu (`/api/Banking/transfer-resilient`):** Kết hợp OCC + **Exponential Backoff & Random Jitter** + **Canonical Lock Ordering** + **Idempotency Key** + **Double-Entry Ledger** (`LedgerEntries`).

## Bắt đầu

### Yêu cầu môi trường
* .NET SDK (phiên bản tương ứng với project trong `Web API/`)
* Microsoft SQL Server & SQL Server Management Studio (SSMS)
* Trình duyệt web (để chạy Security Demo Dashboard) hoặc Postman / Burp Suite

### Chạy dự án trên máy local
1. Mở thư mục `Web API/` và cập nhật chuỗi kết nối (`ConnectionStrings:DefaultConnection`) trong file `appsettings.json` trỏ tới SQL Server trên máy.
2. Mở terminal tại thư mục chứa file `.csproj` và chạy:
```bash
dotnet restore
dotnet build
dotnet run
